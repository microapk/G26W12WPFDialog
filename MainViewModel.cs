using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace G26W12WPFDialog;

public partial class MainViewModel(Func<Gundam?> showDialog) : ObservableObject {
    [ObservableProperty]
    private string _resultText = "";

    // 응용: 지금까지 추가한 기체 수
    [ObservableProperty]
    private int _count = 0;

    [RelayCommand]
    private void Add() {
        if (showDialog() is not { } item) return;

        // 응용: 파일럿을 입력한 경우에만 뒤에 덧붙임
        string pilot = item.Pilot is null ? "" : $" (파일럿: {item.Pilot})";

        ResultText += $"{item.Faction}의 {item.Model} {item.Name.WithSubject()} 추가되었습니다.{pilot}\n";
        Count++;
    }
}
