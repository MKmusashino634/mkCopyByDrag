using mkCopyByDrag.Enums;
using mkCopyByDrag.Models;
using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace mkCopyByDrag.Views {
	public partial class ToastWindow : Window {

		[DllImport("user32.dll")]
		[return: MarshalAs(UnmanagedType.Bool)]
		private static extern bool GetCursorPos(out POINT lpPoint);

		[StructLayout(LayoutKind.Sequential)]
		private struct POINT { public int X; public int Y; }

		private readonly AppConfig _config;

		public ToastWindow(string title, string content, ToastType type = ToastType.Info) {
			InitializeComponent();

			// 設定の読み込み
			_config=AppConfig.Load();

			// 初期透過度の適用
			this.Opacity=_config.ToastOpacity;

			TitleText.Text=title;
			ContentText.Text=content.Replace("\r", "").Replace("\n", " ");

			// --- 動的な色の適用 (BrushConverterを利用) ---
			var bc = new BrushConverter();
			
			System.Windows.Media.Brush bgBrush = System.Windows.Media.Brushes.Black;
			System.Windows.Media.Brush textBrush = System.Windows.Media.Brushes.White;

			try {
				switch (type) {
					case ToastType.Warning:
						IconText.Text="⚠️";
						bgBrush=(System.Windows.Media.Brush)bc.ConvertFromString(_config.WarningBgColor)!;
						textBrush=(System.Windows.Media.Brush)bc.ConvertFromString(_config.WarningTextColor)!;
						break;
					case ToastType.Error:
						IconText.Text="❌";
						bgBrush=(System.Windows.Media.Brush)bc.ConvertFromString(_config.ErrorBgColor)!;
						textBrush=(System.Windows.Media.Brush)bc.ConvertFromString(_config.ErrorTextColor)!;
						break;
					case ToastType.Info:
					default:
						IconText.Text="ℹ️";
						bgBrush=(System.Windows.Media.Brush)bc.ConvertFromString(_config.InfoBgColor)!;
						textBrush=(System.Windows.Media.Brush)bc.ConvertFromString(_config.InfoTextColor)!;
						break;
				}
			}
			catch {
				// ユーザーが設定画面で無効なカラーコードを入力した場合の例外ハンドリング
				bgBrush=new SolidColorBrush(System.Windows.Media.Color.FromArgb(0xEE, 0x22, 0x22, 0x22));
				textBrush=System.Windows.Media.Brushes.White;
			}

			ToastBorder.Background=bgBrush;
			ToastBorder.BorderBrush=textBrush;
			IconText.Foreground=textBrush;
			TitleText.Foreground=textBrush;
			// ---------------------------------------------
		}

		private void Window_Loaded(object sender, RoutedEventArgs e) {
			GetCursorPos(out POINT cursorPos);

			double dpiX = 1.0;
			double dpiY = 1.0;
			var source = PresentationSource.FromVisual(this);
			if (source?.CompositionTarget!=null) {
				dpiX=source.CompositionTarget.TransformFromDevice.M11;
				dpiY=source.CompositionTarget.TransformFromDevice.M22;
			}

			double logicalCursorX = cursorPos.X*dpiX;
			double logicalCursorY = cursorPos.Y*dpiY;
			double newLeft = logicalCursorX+_config.ToastOffsetX;
			double newTop = logicalCursorY+_config.ToastOffsetY;
			// --------------------------------------------------

			var workArea = SystemParameters.WorkArea;

			if (workArea.Right<newLeft+this.Width) {
				newLeft=logicalCursorX-this.Width-_config.ToastOffsetX;
			}
			if (workArea.Bottom<newTop+this.Height) {
				newTop=logicalCursorY-this.Height-_config.ToastOffsetY;
			}

			this.Left=newLeft;
			this.Top=newTop;

			var fadeOutAnimation = new DoubleAnimation
			{
				From=_config.ToastOpacity,
				To=0.0,
				Duration=new Duration(TimeSpan.FromSeconds(_config.ToastFadeOutSeconds)),
				BeginTime=TimeSpan.FromSeconds(_config.ToastDisplaySeconds)
			};

			fadeOutAnimation.Completed+=(s, args) => this.Close();

			// UIスレッドでアニメーションを開始
			this.BeginAnimation(Window.OpacityProperty, fadeOutAnimation);
			// ------------------------------------------------
		}
	}
}