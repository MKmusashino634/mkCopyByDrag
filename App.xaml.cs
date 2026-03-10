using H.NotifyIcon;
using H.NotifyIcon.EfficiencyMode;
using mkCopyByDrag.Enums;
using mkCopyByDrag.Views;
using System.Threading;
using System.Windows;

namespace mkCopyByDrag {
	public partial class App : System.Windows.Application {
		private static Mutex? _mutex;

		protected override void OnStartup(StartupEventArgs e) {
			const string appName = "mkCopyByDrag_SingleInstance_Mutex";

			// check mutex
			_mutex=new Mutex(true, appName, out bool createdNew);

			if (!createdNew) {
				// already run
				var toast = new ToastWindow("警告", "アプリケーションは既に実行中です。", ToastType.Warning);
				toast.ShowDialog();

				Current.Shutdown();
				return;
			}

			// ---------------------------------------------------------------------------------
			// --- アプリケーション全体をWindows 11のエコモード(Efficiency Mode)に設定 ---
			// これにより、バックグラウンド常駐時のCPUリソース消費や電力消費を最小限に抑えます
			if (System.Environment.OSVersion.Version.Major>=10) {
				// Windows 10以上の場合のみ実行
				EfficiencyModeUtilities.SetEfficiencyMode(true);
			}
			// ---------------------------------------------------------------------------------

			base.OnStartup(e);

			// display MainWindow
			var mainWindow = new MainWindow();
			mainWindow.Show();
		}

		protected override void OnExit(ExitEventArgs e) {
			// release Mutex
			if (_mutex!=null) {
				_mutex.ReleaseMutex();
				_mutex.Dispose();
			}
			base.OnExit(e);
		}
	}
}