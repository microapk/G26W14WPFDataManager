using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace G26W14WPFDataManager;

public partial class GundamViewModel(
    IGundamRepository repository,
    Func<Gundam?> showDialog
) : ObservableObject {
    [ObservableProperty]
    private ObservableCollection<Gundam> _gundams = new(repository.GetAll());

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(RemoveCommand))]
    private Gundam? _selectedMS;

    private void Reload() => Gundams = new(repository.GetAll());

    [RelayCommand]
    private void Add() {
        if (showDialog() is { } item) {
            repository.Add(item);
            Reload();
        }
    }

    // 선택된 행이 있으면 true. 삭제 버튼 활성화 조건
    private bool HasSelection() => SelectedMS is not null;

    [RelayCommand(CanExecute = nameof(HasSelection))]
    private void Remove() {
        if (SelectedMS is { } item) {
            repository.Remove(item.Id);
            Reload();
        }
    }
}
