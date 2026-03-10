using System;
using System.IO;
using System.Text.Json;
using mkCopyByDrag.Services;

namespace mkCopyByDrag.Models {
	public class AppConfig {
		// -----------------------------------------------------------------------------
		// --- ペーストキー設定 ---
		public int ActiveKeyVk { get; set; } = HotkeyPasteService.VK_NONCONVERT;

		// --- コピーモードの設定 (デフォルト = 自動コピー) ---
		public bool IsAutoCopyMode { get; set; } = false;

		// --- トーストの動作設定 ---
		public double ToastOpacity { get; set; } = 0.8;            // 透過度 (0.0 ~ 1.0)
		public double ToastDisplaySeconds { get; set; } = 1.0;     // 表示時間 (フェードアウト開始までの待機時間)
		public double ToastFadeOutSeconds { get; set; } = 0.5;        // フェードアウトアニメーションにかかる時間
		public double ToastOffsetX { get; set; } = 100;             // マウスからのX座標オフセット
		public double ToastOffsetY { get; set; } = 100;           // マウスからのY座標オフセット

		// --- トーストのデザイン設定 (16進数カラーコード) ---
		public string InfoBgColor { get; set; } = "#EE222222";
		public string InfoTextColor { get; set; } = "#FFFFFF";
		public string WarningBgColor { get; set; } = "#EE222222";
		public string WarningTextColor { get; set; } = "#FFFF00";
		public string ErrorBgColor { get; set; } = "#EE222222";
		public string ErrorTextColor { get; set; } = "#FF5555";
		// -----------------------------------------------------------------------------

		private static string GetConfigFilePath() {
			string folderPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "mkCopyByDrag");
			if (!Directory.Exists(folderPath)) {
				Directory.CreateDirectory(folderPath);
			}
			return Path.Combine(folderPath, "config.json");
		}

		public static AppConfig Load() {
			string filePath = GetConfigFilePath();
			if (File.Exists(filePath)) {
				try {
					string json = File.ReadAllText(filePath);
					var config = JsonSerializer.Deserialize<AppConfig>(json);
					if (config!=null)
						return config;
				}
				catch { }
			}
			return new AppConfig();
		}

		public void Save() {
			try {
				string filePath = GetConfigFilePath();
				var options = new JsonSerializerOptions { WriteIndented=true };
				string json = JsonSerializer.Serialize(this, options);
				File.WriteAllText(filePath, json);
			}
			catch { }
		}
	}
}