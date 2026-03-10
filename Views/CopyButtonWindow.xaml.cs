using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Interop;

namespace mkCopyByDrag.Views {
	public partial class CopyButtonWindow : Window {
		private Action? _onCopyClicked;

		[DllImport("user32.dll")]
		private static extern int GetWindowLong(IntPtr hwnd, int index);

		[DllImport("user32.dll")]
		private static extern int SetWindowLong(IntPtr hwnd, int index, int newStyle);

		private const int GWL_EXSTYLE = -20;
		private const int WS_EX_NOACTIVATE = 0x08000000;

		public CopyButtonWindow() {
			InitializeComponent();
		}

		// 指定されたマウス座標の少し右下にボタンを表示する
		public void ShowAt(int physicalX, int physicalY, Action onCopyClicked) {
			_onCopyClicked=onCopyClicked;

			double dpiX = 1.0;
			double dpiY = 1.0;
			var source = PresentationSource.FromVisual(this);
			if (source?.CompositionTarget!=null) {
				dpiX=source.CompositionTarget.TransformFromDevice.M11;
				dpiY=source.CompositionTarget.TransformFromDevice.M22;
			}

			this.Left=(physicalX*dpiX)+10;
			this.Top=(physicalY*dpiY)+15;

			// 画面外にはみ出す場合の補正
			var workArea = SystemParameters.WorkArea;
			if (this.Left+this.Width>workArea.Right)
				this.Left=(physicalX*dpiX)-this.Width-10;
			if (this.Top+this.Height>workArea.Bottom)
				this.Top=(physicalY*dpiY)-this.Height-15;

			this.Show();
		}

		protected override void OnSourceInitialized(EventArgs e) {
			base.OnSourceInitialized(e);
			var hwnd = new WindowInteropHelper(this).Handle;

			int exStyle = GetWindowLong(hwnd, GWL_EXSTYLE);
			SetWindowLong(hwnd, GWL_EXSTYLE, exStyle|WS_EX_NOACTIVATE);

			var source = PresentationSource.FromVisual(this) as HwndSource;
			source?.AddHook(WndProc);
		}

		// Win32フック：クリックされてもフォーカスを奪わない（元のテキスト選択を維持する）ための制御
		private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled) {
			const int WM_MOUSEACTIVATE = 0x0021;
			const int MA_NOACTIVATE = 3;
			if (msg==WM_MOUSEACTIVATE) {
				handled=true;
				return (IntPtr)MA_NOACTIVATE;
			}
			return IntPtr.Zero;
		}

		private async void Border_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e) {
			e.Handled=true;
			this.Hide();
			await Task.Delay(100);
			_onCopyClicked?.Invoke();
		}
	}
}