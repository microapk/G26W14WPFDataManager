using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace G26W14WPFDataManager;

public partial class GundamDialogViewModel : ObservableObject {
    public string[] Factions { get; } = ["연방군", "지온군", "기타"];

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(OkCommand))]
    private string _name = "";

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(OkCommand))]
    private string _model = "";

    [ObservableProperty]
    private string _faction = "연방군";

    [ObservableProperty]
    private string _imageUrl = "";

    public Gundam? Result { get; private set; }
    public event Action<bool>? CloseRequested;

    // 이름과 모델이 둘 다 채워졌을 때만 true 반환
    private bool CanOk() =>
        !string.IsNullOrWhiteSpace(Name) && !string.IsNullOrWhiteSpace(Model);

    // CanOk가 true일 때만 확인 버튼 활성화
    [RelayCommand(CanExecute = nameof(CanOk))]
    private void Ok() {
        Result = new(0, Name.Trim(), Model.Trim(), Faction,
            string.IsNullOrWhiteSpace(ImageUrl) ? null : ImageUrl.Trim());
        CloseRequested?.Invoke(true);
    }

    [RelayCommand]
    private void Cancel() => CloseRequested?.Invoke(false);
}
