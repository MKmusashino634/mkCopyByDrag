using CommunityToolkit.Mvvm.ComponentModel;
using mkCopyByDrag.Models;
using System.Windows.Media;

namespace mkCopyByDrag.ViewModels {
	public partial class SettingsViewModel : ObservableObject {
		private readonly AppConfig _config;

		public SettingsViewModel() {
			_config=AppConfig.Load();

			_toastOpacity=_config.ToastOpacity;
			_toastDisplaySeconds=_config.ToastDisplaySeconds;
			_ToastFadeOutSeconds=_config.ToastFadeOutSeconds;
			_toastOffsetX=_config.ToastOffsetX;
			_toastOffsetY=_config.ToastOffsetY;

			_infoBgColor=ParseColor(_config.InfoBgColor);
			_infoTextColor=ParseColor(_config.InfoTextColor);
			_warningBgColor=ParseColor(_config.WarningBgColor);
			_warningTextColor=ParseColor(_config.WarningTextColor);
			_errorBgColor=ParseColor(_config.ErrorBgColor);
			_errorTextColor=ParseColor(_config.ErrorTextColor);
		}

		[ObservableProperty] private double _toastOpacity;
		[ObservableProperty] private double _toastDisplaySeconds;
		[ObservableProperty] private double _ToastFadeOutSeconds;
		[ObservableProperty] private double _toastOffsetX;
		[ObservableProperty] private double _toastOffsetY;

		[ObservableProperty] private System.Windows.Media.Color _infoBgColor;
		[ObservableProperty] private System.Windows.Media.Color _infoTextColor;
		[ObservableProperty] private System.Windows.Media.Color _warningBgColor;
		[ObservableProperty] private System.Windows.Media.Color _warningTextColor;
		[ObservableProperty] private System.Windows.Media.Color _errorBgColor;
		[ObservableProperty] private System.Windows.Media.Color _errorTextColor;

		private System.Windows.Media.Color ParseColor(string hex) {
			try { return (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(hex); }
			catch { return System.Windows.Media.Color.FromArgb(0xEE, 0x22, 0x22, 0x22); }
		}

		protected override void OnPropertyChanged(System.ComponentModel.PropertyChangedEventArgs e) {
			base.OnPropertyChanged(e);

			_config.ToastOpacity=ToastOpacity;
			_config.ToastDisplaySeconds=ToastDisplaySeconds;
			_config.ToastFadeOutSeconds=ToastFadeOutSeconds;
			_config.ToastOffsetX=ToastOffsetX;
			_config.ToastOffsetY=ToastOffsetY;

			_config.InfoBgColor=InfoBgColor.ToString();
			_config.InfoTextColor=InfoTextColor.ToString();
			_config.WarningBgColor=WarningBgColor.ToString();
			_config.WarningTextColor=WarningTextColor.ToString();
			_config.ErrorBgColor=ErrorBgColor.ToString();
			_config.ErrorTextColor=ErrorTextColor.ToString();

			_config.Save();
		}
	}
}