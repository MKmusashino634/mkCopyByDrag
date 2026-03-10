using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using mkCopyByDrag.Services;
using mkCopyByDrag.Enums;
using mkCopyByDrag.Models;
using mkCopyByDrag.Views;
using System;
using System.Threading.Tasks;
using System.Windows;

namespace mkCopyByDrag.ViewModels {
	public partial class MainWindowViewModel : ObservableObject {
		private readonly HotkeyPasteService _hotkeyPasteService;
		private DateTime _lastClipboardUpdate = DateTime.MinValue;
		private readonly AppConfig _appConfig;

		public event EventHandler<(string Title, string Content, ToastType Type)>? ShowToastRequested;

		// サービスにモード変更を伝えるためのイベント
		public event EventHandler<bool>? CopyModeChanged;

		[ObservableProperty]
		[NotifyPropertyChangedFor(nameof(IsHenkanActive))]
		[NotifyPropertyChangedFor(nameof(IsMuhenkanActive))]
		private int _activeKeyVk;

		// コピーモードのプロパティ ---
		[ObservableProperty]
		[NotifyPropertyChangedFor(nameof(IsAutoCopyMode))]
		[NotifyPropertyChangedFor(nameof(IsButtonCopyMode))]
		private bool _isAutoCopyModeInternal;

		public bool IsAutoCopyMode => IsAutoCopyModeInternal;
		public bool IsButtonCopyMode => !IsAutoCopyModeInternal;
		// --------------------------------------

		public bool IsHenkanActive => ActiveKeyVk==HotkeyPasteService.VK_CONVERT;
		public bool IsMuhenkanActive => ActiveKeyVk==HotkeyPasteService.VK_NONCONVERT;

		public MainWindowViewModel(HotkeyPasteService hotkeyPasteService) {
			_hotkeyPasteService=hotkeyPasteService;
			_hotkeyPasteService.HotkeyPressed+=OnHotkeyPressed;
			_hotkeyPasteService.ClipboardUpdated+=OnClipboardUpdated;

			_appConfig=AppConfig.Load();
			ActiveKeyVk=_appConfig.ActiveKeyVk;
			IsAutoCopyModeInternal=_appConfig.IsAutoCopyMode; // ロード
			RegisterActiveHotKey();
		}

		// --- モード切替のコマンド ---
		[RelayCommand]
		private void SetAutoCopy() => SetCopyMode(true);

		[RelayCommand]
		private void SetButtonCopy() => SetCopyMode(false);

		private void SetCopyMode(bool isAuto) {
			IsAutoCopyModeInternal=isAuto;
			_appConfig.IsAutoCopyMode=isAuto;
			_appConfig.Save();
			CopyModeChanged?.Invoke(this, isAuto);
		}
		// -----------------------------------

		[RelayCommand]
		private void SetHenkan() => SetActiveKey(HotkeyPasteService.VK_CONVERT);

		[RelayCommand]
		private void SetMuhenkan() => SetActiveKey(HotkeyPasteService.VK_NONCONVERT);

		[RelayCommand]
		private void OpenSettings() {
			foreach (Window window in System.Windows.Application.Current.Windows) {
				if (window is SettingsWindow) {
					window.Activate();
					return;
				}
			}
			new SettingsWindow().Show();
		}

		[RelayCommand]
		private void ExitApplication() => System.Windows.Application.Current.Shutdown();

		partial void OnActiveKeyVkChanged(int value) {
			_appConfig.ActiveKeyVk=value;
			_appConfig.Save();
		}

		private async void OnHotkeyPressed(int hotkeyId) {
			_hotkeyPasteService.PasteClipboard();
			await ShowToastAsync("ペースト");
		}

		private async void OnClipboardUpdated() {
			if ((DateTime.Now-_lastClipboardUpdate).TotalMilliseconds<500)
				return;
			_lastClipboardUpdate=DateTime.Now;
			await ShowToastAsync("コピー");
		}

		private async Task ShowToastAsync(string title) {
			await Task.Delay(150);

			string content = "";
			ToastType toastType = ToastType.Info;

			try {
				if (System.Windows.Clipboard.ContainsText()) {
					content=System.Windows.Clipboard.GetText();
					if (content.Length>80)
						content=content.Substring(0, 80)+"...";
				}
				else {
					content="(テキスト以外のデータ)";
				}
			}
			catch (Exception ex) {
				content=$"アクセス競合またはエラー: {ex.Message}";
				toastType=ToastType.Error;
			}

			if (string.IsNullOrWhiteSpace(content))
				return;

			ShowToastRequested?.Invoke(this, (title, content, toastType));
		}

		private void SetActiveKey(int vkCode) {
			if (ActiveKeyVk==vkCode)
				return;
			_hotkeyPasteService.UnregisterAll();
			ActiveKeyVk=vkCode;
			RegisterActiveHotKey();
		}

		private void RegisterActiveHotKey() {
			if (ActiveKeyVk==HotkeyPasteService.VK_CONVERT) {
				_hotkeyPasteService.Register(HotkeyPasteService.HOTKEY_ID_HENKAN, HotkeyPasteService.VK_CONVERT);
			}
			else {
				_hotkeyPasteService.Register(HotkeyPasteService.HOTKEY_ID_MUHENKAN, HotkeyPasteService.VK_NONCONVERT);
			}
		}
	}
}