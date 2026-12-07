# G26W12WPFDialog

Modal Dialog로 건담 정보를 입력받는 WPF 프로젝트

- 과목: 비주얼 프로그래밍
- 주차: 12주차 (Dialog)
- 환경: Visual Studio, .NET 10, C#

## 수업에서 배운 내용

- `ShowDialog`와 `DialogResult`로 Modal window 열기와 결과 반환
- Dialog를 MVVM으로 리팩터링 (`CloseRequested` 이벤트, `Func<Gundam?>` 주입)
- `NotifyCanExecuteChangedFor`와 `CanExecute`로 확인 버튼 활성화 제어

## 응용한 내용

- 파일럿 입력란 추가 (선택 입력이라 확인 버튼 조건에는 넣지 않음)
- 추가한 기체 수를 메인 창 아래에 표시 (`Count`, StringFormat)

## 주요 파일

| 파일 | 역할 |
| --- | --- |
| `Gundam.cs` | Gundam record와 조사 처리 확장 메서드 |
| `GundamDialogViewModel.cs` | 다이얼로그 입력값, 확인 / 취소 Command |
| `GundamDlg.xaml` | 다이얼로그 화면 |
| `MainViewModel.cs` | 결과 텍스트와 추가 Command |
| `MainWindow.xaml.cs` | 다이얼로그를 여는 delegate 주입 |

## 실행 방법

1. `G26W12WPFDialog.csproj`를 Visual Studio로 열기
2. NuGet 패키지 복원 (처음 빌드할 때 자동으로 됨)
3. Ctrl + F5로 실행

## 실행 화면

![실행 화면](screenshot.png)
