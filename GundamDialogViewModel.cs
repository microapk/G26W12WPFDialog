using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace G26W12WPFDialog;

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

    // 응용: 파일럿은 비워둬도 되는 선택 입력이라서 OkCommand 조건에는 넣지 않음
    [ObservableProperty]
    private string _pilot = "";

    public Gundam? Result { get; private set; }
    public event Action<bool>? CloseRequested;

    // 이름과 모델이 둘 다 채워졌을 때만 true 반환
    private bool CanOk() =>
        !string.IsNullOrWhiteSpace(Name) && !string.IsNullOrWhiteSpace(Model);

    // CanOk가 true일 때만 확인 버튼 활성화
    [RelayCommand(CanExecute = nameof(CanOk))]
    private void Ok() {
        Result = new(Name.Trim(), Model.Trim(), Faction,
            string.IsNullOrWhiteSpace(Pilot) ? null : Pilot.Trim());
        CloseRequested?.Invoke(true);
    }

    [RelayCommand]
    private void Cancel() => CloseRequested?.Invoke(false);
}
