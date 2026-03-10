using mkCopyByDrag.Models;
using mkCopyByDrag.Services;
using mkCopyByDrag.ViewModels;
using System;
using System.Windows;
using System.Windows.Interop;

namespace mkCopyByDrag.Views {
	public partial class MainWindow : Window {
		private HotkeyPasteService? _hotkeyPasteService;
		private DragCopyService? _dragCopyService;
		private MainWindowViewModel? _viewModel;
		private CopyButtonWindow? _copyButtonWindow;

		public MainWindow() {
			InitializeComponent();

			// --------------------------------------------------------------------------
			// -- Visual StudioのXAMLデザイナーによるバックグラウンド実行を防止 ---
			// これがないと、ビルド時やXAMLを開いた時にOSのフックやタスクトレイ登録が走る
			if (System.ComponentModel.DesignerProperties.GetIsInDesignMode(this)) {
				return;
			}
			// --------------------------------------------------------------------------

			var helper = new WindowInteropHelper(this);
			helper.EnsureHandle();
			IntPtr handle = helper.Handle;

			_hotkeyPasteService=new HotkeyPasteService(handle);
			_dragCopyService=new DragCopyService();
			_copyButtonWindow=new CopyButtonWindow();

			_viewModel=new MainWindowViewModel(_hotkeyPasteService);

			_dragCopyService.IsAutoCopyMode=_viewModel.IsAutoCopyMode;
			_viewModel.CopyModeChanged+=(s, isAuto) => {
				_dragCopyService.IsAutoCopyMode=isAuto;
			};

			// Serviceからのボタン表示要求を処理
			_dragCopyService.ShowCopyButtonRequested+=(s, pt) => {
				Dispatcher.Invoke(() => {
					if (_copyButtonWindow!=null) {
						_copyButtonWindow.ShowAt(pt.x, pt.y, () => {
							_dragCopyService.SendCtrlC(); // ユーザー環境のメソッド名に合わせて実行
						});
					}
				});
			};

			// 外側がクリックされたらボタンを隠す（キャンセル処理）
			_dragCopyService.GlobalMouseClickDetected+=(s, pt) => {
				Dispatcher.Invoke(() => {
					if (_copyButtonWindow!=null&&_copyButtonWindow.IsVisible) {
						double dpiX = 1.0;
						double dpiY = 1.0;
						var source = PresentationSource.FromVisual(_copyButtonWindow);
						if (source?.CompositionTarget!=null) {
							dpiX=source.CompositionTarget.TransformFromDevice.M11;
							dpiY=source.CompositionTarget.TransformFromDevice.M22;
						}

						double logicalX = pt.x*dpiX;
						double logicalY = pt.y*dpiY;

						// マウスクリックの座標がボタンの領域「外」であれば非表示にする
						if (logicalX<_copyButtonWindow.Left||logicalX>_copyButtonWindow.Left+_copyButtonWindow.ActualWidth||
							logicalY<_copyButtonWindow.Top||logicalY>_copyButtonWindow.Top+_copyButtonWindow.ActualHeight) {
							_copyButtonWindow.Hide();
						}
					}
				});
			};

			_viewModel.ShowToastRequested+=(s, args) => {
				var toast = new ToastWindow(args.Title, args.Content, args.Type);
				toast.Show();
			};

			this.DataContext=_viewModel;
		}

		private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e) {
			_hotkeyPasteService?.Dispose();
			_dragCopyService?.Dispose();
			_copyButtonWindow?.Close();
			MyNotifyIcon.Dispose();
		}
	}
}