using System.Windows;

namespace G26W12WPFDialog;

public partial class MainWindow : Window {
    public MainWindow() {
        InitializeComponent();

        // 버튼을 누를 때마다 새 창과 새 ViewModel을 만들어서 입력을 초기화
        DataContext = new MainViewModel(() => {
            var viewModel = new GundamDialogViewModel();
            var dialog = new GundamDlg(viewModel) { Owner = this };
            return dialog.ShowDialog() == true ? viewModel.Result : null;
        });
    }
}
