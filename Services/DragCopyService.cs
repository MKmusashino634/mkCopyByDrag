using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace mkCopyByDrag.Services {
	public class DragCopyService : IDisposable {
		public bool IsAutoCopyMode { get; set; } = true;
		public event EventHandler<NativeInterop.POINT>? ShowCopyButtonRequested;
		public event EventHandler<NativeInterop.POINT>? GlobalMouseClickDetected;

		private IntPtr _hookId = IntPtr.Zero;
		private readonly NativeInterop.LowLevelMouseProc _proc; // GC回避のために保持

		private NativeInterop.POINT _mouseDownPoint;
		private bool _isDragging = false;
		private const int DragThreshold = 10; // 10px以上移動でドラッグと判定

		public DragCopyService() {
			_proc=HookCallback;
			_hookId=SetHook(_proc);
		}

		private IntPtr SetHook(NativeInterop.LowLevelMouseProc proc) {
			using (Process curProcess = Process.GetCurrentProcess())
			using (ProcessModule curModule = curProcess.MainModule!) {
				return NativeInterop.SetWindowsHookEx(NativeInterop.WH_MOUSE_LL, proc,
					NativeInterop.GetModuleHandle(curModule.ModuleName), 0);
			}
		}

		private IntPtr HookCallback(int nCode, IntPtr wParam, IntPtr lParam) {
			if (nCode>=0) {
				var hookStruct = Marshal.PtrToStructure<NativeInterop.MSLLHOOKSTRUCT>(lParam);

				if (wParam==(IntPtr)NativeInterop.WM_LBUTTONDOWN) {
					GlobalMouseClickDetected?.Invoke(this, hookStruct.pt);
					_mouseDownPoint=hookStruct.pt;
					_isDragging=true;
				}
				else if (wParam==(IntPtr)NativeInterop.WM_LBUTTONUP&&_isDragging) {
					_isDragging=false;
					int dx = hookStruct.pt.x-_mouseDownPoint.x;
					int dy = hookStruct.pt.y-_mouseDownPoint.y;

					// 移動距離が閾値を超えていればドラッグと判定
					if (Math.Abs(dx)>DragThreshold||Math.Abs(dy)>DragThreshold) {
						EvaluateAndCopy();
					}
				}
			}
			return NativeInterop.CallNextHookEx(_hookId, nCode, wParam, lParam);
		}

		// ------------------------------------------------
		//*
		private async void EvaluateAndCopy() {
			// add 50ms delay
			await Task.Delay(50);

			NativeInterop.CURSORINFO pci = new NativeInterop.CURSORINFO();
			pci.cbSize=Marshal.SizeOf(typeof(NativeInterop.CURSORINFO));

			if (NativeInterop.GetCursorInfo(ref pci)) {
				// システムの標準I-Beam（テキスト入力カーソル）のハンドルを取得
				IntPtr hIBeam = NativeInterop.LoadCursor(IntPtr.Zero, NativeInterop.IDC_IBEAM);

				// 現在のカーソルがテキスト選択用カーソルであれば、テキストを選択したとみなしてCtrl+Cを送信
				if (pci.hCursor==hIBeam) {
					if (IsAutoCopyMode) {
						SendCtrlC();
					}
					else {
						// ボタンの表示を要求
						ShowCopyButtonRequested?.Invoke(this, pci.ptScreenPos);
					}
				}
			}
		}

		public void SendCtrlC() {
			NativeInterop.INPUT[] inputs = new NativeInterop.INPUT[4];

			inputs[0].type=NativeInterop.INPUT_KEYBOARD;
			inputs[0].U.ki.wVk=NativeInterop.VK_CONTROL;

			inputs[1].type=NativeInterop.INPUT_KEYBOARD;
			inputs[1].U.ki.wVk=NativeInterop.VK_C;

			inputs[2].type=NativeInterop.INPUT_KEYBOARD;
			inputs[2].U.ki.wVk=NativeInterop.VK_C;
			inputs[2].U.ki.dwFlags=NativeInterop.KEYEVENTF_KEYUP;

			inputs[3].type=NativeInterop.INPUT_KEYBOARD;
			inputs[3].U.ki.wVk=NativeInterop.VK_CONTROL;
			inputs[3].U.ki.dwFlags=NativeInterop.KEYEVENTF_KEYUP;

			NativeInterop.SendInput((uint)inputs.Length, inputs, NativeInterop.INPUT.Size);
		}
		//*/
		/*
		private async void EvaluateAndCopy() {
			// 50ms to 150ms
			await Task.Delay(150);

			NativeInterop.CURSORINFO pci = new NativeInterop.CURSORINFO();
			pci.cbSize=Marshal.SizeOf(typeof(NativeInterop.CURSORINFO));

			if (NativeInterop.GetCursorInfo(ref pci)) {
				IntPtr hIBeam = NativeInterop.LoadCursor(IntPtr.Zero, NativeInterop.IDC_IBEAM);
				if (pci.hCursor==hIBeam) {
					await SendCtrlCAsync();
				}
			}
		}
		private async Task SendCtrlCAsync() {
			// add 20ms

			// 1. Ctrl キー押下
			NativeInterop.INPUT[] ctrlDown = new NativeInterop.INPUT[1];
			ctrlDown[0].type=NativeInterop.INPUT_KEYBOARD;
			ctrlDown[0].U.ki.wVk=NativeInterop.VK_CONTROL;
			NativeInterop.SendInput((uint)ctrlDown.Length, ctrlDown, NativeInterop.INPUT.Size);

			await Task.Delay(20); // 確実な修飾キーの認識を待つ

			// 2. C キー押下
			NativeInterop.INPUT[] cDown = new NativeInterop.INPUT[1];
			cDown[0].type=NativeInterop.INPUT_KEYBOARD;
			cDown[0].U.ki.wVk=NativeInterop.VK_C;
			NativeInterop.SendInput((uint)cDown.Length, cDown, NativeInterop.INPUT.Size);

			await Task.Delay(20); // キーボードの底打ち時間を模倣

			// 3. C キー離す
			NativeInterop.INPUT[] cUp = new NativeInterop.INPUT[1];
			cUp[0].type=NativeInterop.INPUT_KEYBOARD;
			cUp[0].U.ki.wVk=NativeInterop.VK_C;
			cUp[0].U.ki.dwFlags=NativeInterop.KEYEVENTF_KEYUP;
			NativeInterop.SendInput((uint)cUp.Length, cUp, NativeInterop.INPUT.Size);

			await Task.Delay(10); // 微小な待機

			// 4. Ctrl キー離す
			NativeInterop.INPUT[] ctrlUp = new NativeInterop.INPUT[1];
			ctrlUp[0].type=NativeInterop.INPUT_KEYBOARD;
			ctrlUp[0].U.ki.wVk=NativeInterop.VK_CONTROL;
			ctrlUp[0].U.ki.dwFlags=NativeInterop.KEYEVENTF_KEYUP;
			NativeInterop.SendInput((uint)ctrlUp.Length, ctrlUp, NativeInterop.INPUT.Size);
		}
		//*/
		// ------------------------------------------------

		public void Dispose() {
			if (_hookId!=IntPtr.Zero) {
				NativeInterop.UnhookWindowsHookEx(_hookId);
				_hookId=IntPtr.Zero;
			}
			GC.SuppressFinalize(this);
		}
	}
}