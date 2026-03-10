using System;
using System.Runtime.InteropServices;
using System.Windows.Interop;

namespace mkCopyByDrag.Services {
	public delegate void HotkeyEventHandler(int hotkeyId);
	public delegate void ClipboardUpdatedEventHandler();

	public class HotkeyPasteService : IDisposable {
		[DllImport("user32.dll")]
		private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

		[DllImport("user32.dll")]
		private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

		[DllImport("user32.dll", SetLastError = true)]
		private static extern bool AddClipboardFormatListener(IntPtr hwnd);

		[DllImport("user32.dll", SetLastError = true)]
		private static extern bool RemoveClipboardFormatListener(IntPtr hwnd);

		private const int WM_CLIPBOARDUPDATE = 0x031D;
		public const int VK_CONVERT = 0x1C;
		public const int VK_NONCONVERT = 0x1D;
		public const int HOTKEY_ID_HENKAN = 9000;
		public const int HOTKEY_ID_MUHENKAN = 9001;
		private const int WM_HOTKEY = 0x0312;
		private const uint MOD_NONE = 0x0000;

		private IntPtr _windowHandle;
		private HwndSource? _source;

		public event HotkeyEventHandler? HotkeyPressed;
		public event ClipboardUpdatedEventHandler? ClipboardUpdated;

		public HotkeyPasteService(IntPtr windowHandle) {
			_windowHandle=windowHandle;
			_source=HwndSource.FromHwnd(_windowHandle);
			_source.AddHook(HwndHook);
			AddClipboardFormatListener(_windowHandle);
		}

		private IntPtr HwndHook(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled) {
			if (msg==WM_HOTKEY) {
				int id = wParam.ToInt32();
				HotkeyPressed?.Invoke(id);
				handled=true;
			}
			else if (msg==WM_CLIPBOARDUPDATE) {
				ClipboardUpdated?.Invoke();
			}
			return IntPtr.Zero;
		}

		public void Register(int hotkeyId, int vkCode) {
			Unregister(hotkeyId);
			RegisterHotKey(_windowHandle, hotkeyId, MOD_NONE, (uint)vkCode);
		}

		public void Unregister(int hotkeyId) {
			UnregisterHotKey(_windowHandle, hotkeyId);
		}

		public void UnregisterAll() {
			Unregister(HOTKEY_ID_HENKAN);
			Unregister(HOTKEY_ID_MUHENKAN);
		}

		public void PasteClipboard() {
			if (System.Windows.Clipboard.ContainsText()) {
				NativeInterop.INPUT[] inputs = new NativeInterop.INPUT[4];

				inputs[0].type=NativeInterop.INPUT_KEYBOARD;
				inputs[0].U.ki.wVk=NativeInterop.VK_CONTROL;

				inputs[1].type=NativeInterop.INPUT_KEYBOARD;
				inputs[1].U.ki.wVk=NativeInterop.VK_V;

				inputs[2].type=NativeInterop.INPUT_KEYBOARD;
				inputs[2].U.ki.wVk=NativeInterop.VK_V;
				inputs[2].U.ki.dwFlags=NativeInterop.KEYEVENTF_KEYUP;

				inputs[3].type=NativeInterop.INPUT_KEYBOARD;
				inputs[3].U.ki.wVk=NativeInterop.VK_CONTROL;
				inputs[3].U.ki.dwFlags=NativeInterop.KEYEVENTF_KEYUP;

				NativeInterop.SendInput((uint)inputs.Length, inputs, NativeInterop.INPUT.Size);
			}
		}

		public void Dispose() {
			UnregisterAll();
			if (_source!=null) {
				RemoveClipboardFormatListener(_windowHandle);
				_source.RemoveHook(HwndHook);
				_source.Dispose();
				_source=null;
			}
			GC.SuppressFinalize(this);
		}
	}
}