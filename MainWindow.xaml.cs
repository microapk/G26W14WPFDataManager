using System.Windows;

namespace G26W14WPFDataManager;

public partial class MainWindow : Window {
    public MainWindow() {
        InitializeComponent();

        // 저장소 구현체는 이 한 줄만 바꾸면 교체됨. ViewModel은 그대로
        // IGundamRepository repository = new EfGundamRepository();
        // IGundamRepository repository = new SqlGundamRepository();
        IGundamRepository repository = new JsonGundamRepository();

        DataContext = new GundamViewModel(repository, () => {
            var viewModel = new GundamDialogViewModel();
            var dialog = new GundamDlg(viewModel) { Owner = this };
            return dialog.ShowDialog() == true ? viewModel.Result : null;
        });
    }
}
