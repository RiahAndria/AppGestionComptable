using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;

namespace Stage.ViewModels;

public partial class ProfilePageViewModel : ViewModelBase
{
    private readonly Action _logout;

    [ObservableProperty]
    private string _login = string.Empty;

    [ObservableProperty]
    private string _firstName = string.Empty;

    [ObservableProperty]
    private string _email = string.Empty;

    [ObservableProperty]
    private string _phone = string.Empty;

    [ObservableProperty]
    private string _newPassword = string.Empty;

    [ObservableProperty]
    private string _confirmNewPassword = string.Empty;

    [ObservableProperty]
    private string _feedbackMessage = string.Empty;

    public ProfilePageViewModel(Action logout)
        : base("Profil utilisateur", "Informations du compte et coordonnées personnelles")
    {
        _logout = logout;
    }

    public string UserId => "Non attribué";

    public string AccountStatus => "Non renseigné";

    public string FailedLoginCount => "Non renseigné";

    public string CreatedAt => "Non renseignée";

    public string LastLoginAt => "Non renseignée";

    public bool HasFeedback => !string.IsNullOrWhiteSpace(FeedbackMessage);

    [RelayCommand]
    private void SaveProfile()
    {
        if (NewPassword != ConfirmNewPassword)
        {
            FeedbackMessage = "La confirmation du nouveau mot de passe ne correspond pas.";
            return;
        }

        FeedbackMessage =
            "La base de données n’est pas connectée : les modifications ne sont pas enregistrées.";
    }

    [RelayCommand]
    private void Logout() => _logout();

    partial void OnFeedbackMessageChanged(string value) =>
        OnPropertyChanged(nameof(HasFeedback));
}
