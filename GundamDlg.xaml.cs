using System.Windows;

namespace G26W12WPFDialog;

public partial class GundamDlg : Window {
    public GundamDlg(GundamDialogViewModel viewModel) {
        InitializeComponent();

        DataContext = viewModel;
        viewModel.CloseRequested += OnCloseRequested;
        // 메모리 누수 방지를 위해 창이 닫히면 이벤트 연결 해제
        Closed += (_, _) => viewModel.CloseRequested -= OnCloseRequested;
    }

    // DialogResult는 Window의 속성이라서 View에서만 설정
    private void OnCloseRequested(bool accepted) => DialogResult = accepted;
}
