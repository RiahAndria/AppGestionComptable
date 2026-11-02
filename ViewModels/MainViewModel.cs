using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Stage.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty]
    private ViewModelBase _currentPage;

    public MainViewModel() : base("Gestion Financière", "Modules de gestion")
    {
        _currentPage = new DashboardViewModel();
    }

    [RelayCommand]
    private void ShowDashboard() => CurrentPage = new DashboardViewModel();

    [RelayCommand]
    private void ShowFacturation() => CurrentPage = new FacturationViewModel();

    [RelayCommand]
    private void ShowReglements() => CurrentPage = new ReglementsViewModel();

    [RelayCommand]
    private void ShowComptabilite() => CurrentPage = new ComptabiliteViewModel();
}
