# G26W14WPFDataManager

MVVM + Repository 구조로 건담 데이터를 저장하는 WPF 프로젝트

- 과목: 비주얼 프로그래밍
- 주차: 14주차 (Repository)
- 환경: Visual Studio, .NET 10, C#

## 수업에서 배운 내용

- Repository interface(`IGundamRepository`)와 생성자 DI
- EF Core(ORM) 구현체와 SQL(ADO.NET) 구현체로 SQLite 연결
- using 선언으로 자원 해제, 매개변수로 SQL Injection 방지

## 응용한 내용

- 세 번째 구현체 `JsonGundamRepository` 추가: DB 없이 `gundams.json`에 저장
- ViewModel은 수정하지 않고 `MainWindow.xaml.cs`의 한 줄만 바꿔서 저장소 교체
- JSON 저장 시 한글이 깨져 보이지 않도록 Encoder 지정, Id 자동 증가 직접 구현

## 주요 파일

| 파일 | 역할 |
| --- | --- |
| `Repository/IGundamRepository.cs` | 저장소 interface |
| `Repository/EFCore/` | EF Core 구현체 |
| `Repository/SQL/` | SQL 구현체 |
| `Repository/Json/JsonGundamRepository.cs` | JSON 파일 구현체 (응용) |
| `ViewModel/GundamViewModel.cs` | 목록, 추가 / 삭제 Command |
| `Dialog/` | 입력 다이얼로그 |

## 실행 방법

1. `G26W14WPFDataManager.csproj`를 Visual Studio로 열기
2. NuGet 패키지 복원 (처음 빌드할 때 자동으로 됨)
3. Ctrl + F5로 실행

## 참고

- NuGet: CommunityToolkit.Mvvm, Microsoft.Data.Sqlite, Microsoft.EntityFrameworkCore.Sqlite (10 버전대)
- `gundams.db`, `gundams.json`은 실행 폴더(bin)에 생성되며 저장소에는 올리지 않음
- 초기 데이터의 이미지 주소는 비어 있음. 추가 다이얼로그에서 이미지 주소를 입력하면 오른쪽에 표시됨

## 실행 화면

![실행 화면](screenshot.png)
