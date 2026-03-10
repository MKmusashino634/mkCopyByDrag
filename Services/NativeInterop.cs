using System;
using System.Runtime.InteropServices;

namespace mkCopyByDrag.Services {
	// Win32 APIの定数と構造体を集約する静的クラス
	public static class NativeInterop {
		// --- SendInput 関連 ---
		[DllImport("user32.dll", SetLastError = true)]
		public static extern uint SendInput(uint nInputs, INPUT[] pInputs, int cbSize);

		public const int INPUT_KEYBOARD = 1;
		public const uint KEYEVENTF_KEYUP = 0x0002;
		public const ushort VK_CONTROL = 0x11;
		public const ushort VK_C = 0x43;
		public const ushort VK_V = 0x56;

		[StructLayout(LayoutKind.Sequential)]
		public struct INPUT {
			public uint type;
			public InputUnion U;
			public static int Size => Marshal.SizeOf(typeof(INPUT));
		}

		[StructLayout(LayoutKind.Explicit)]
		public struct InputUnion {
			[FieldOffset(0)] public MOUSEINPUT mi;
			[FieldOffset(0)] public KEYBDINPUT ki;
			[FieldOffset(0)] public HARDWAREINPUT hi;
		}

		[StructLayout(LayoutKind.Sequential)]
		public struct KEYBDINPUT {
			public ushort wVk;
			public ushort wScan;
			public uint dwFlags;
			public uint time;
			public IntPtr dwExtraInfo;
		}

		[StructLayout(LayoutKind.Sequential)]
		public struct MOUSEINPUT {
			public int dx; public int dy; public uint mouseData;
			public uint dwFlags; public uint time; public IntPtr dwExtraInfo;
		}

		[StructLayout(LayoutKind.Sequential)]
		public struct HARDWAREINPUT {
			public uint uMsg; public ushort wParamL; public ushort wParamH;
		}

		// --- Mouse Hook 関連 ---
		public delegate IntPtr LowLevelMouseProc(int nCode, IntPtr wParam, IntPtr lParam);

		[DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
		public static extern IntPtr SetWindowsHookEx(int idHook, LowLevelMouseProc lpfn, IntPtr hMod, uint dwThreadId);

		[DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
		[return: MarshalAs(UnmanagedType.Bool)]
		public static extern bool UnhookWindowsHookEx(IntPtr hhk);

		[DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
		public static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);

		[DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
		public static extern IntPtr GetModuleHandle(string lpModuleName);

		public const int WH_MOUSE_LL = 14;
		public const int WM_LBUTTONDOWN = 0x0201;
		public const int WM_LBUTTONUP = 0x0202;

		[StructLayout(LayoutKind.Sequential)]
		public struct POINT {
			public int x;
			public int y;
		}

		[StructLayout(LayoutKind.Sequential)]
		public struct MSLLHOOKSTRUCT {
			public POINT pt;
			public uint mouseData;
			public uint flags;
			public uint time;
			public IntPtr dwExtraInfo;
		}

		// --- Cursor Info 関連 ---
		[DllImport("user32.dll")]
		public static extern bool GetCursorInfo(ref CURSORINFO pci);

		[DllImport("user32.dll")]
		public static extern IntPtr LoadCursor(IntPtr hInstance, int lpCursorName);

		[StructLayout(LayoutKind.Sequential)]
		public struct CURSORINFO {
			public int cbSize;
			public int flags;
			public IntPtr hCursor;
			public POINT ptScreenPos;
		}

		public const int IDC_IBEAM = 32513;
	}
}