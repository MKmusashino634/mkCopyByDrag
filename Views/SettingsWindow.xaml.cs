using mkCopyByDrag.ViewModels;
using System.Windows;

namespace mkCopyByDrag.Views {
	public partial class SettingsWindow : Window {
		public SettingsWindow() {
			InitializeComponent();
			this.DataContext=new SettingsViewModel();
		}
	}
}