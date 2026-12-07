using System;
using System.Globalization;
using System.IO;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Stage.Services;

namespace Stage.ViewModels;

public partial class ProfilePageViewModel : ViewModelBase
{
    private readonly AuthenticationApiClient _authenticationApiClient;
    private readonly string _accessToken;
    private readonly Func<Task> _logout;
    private readonly Func<Task> _logoutAfterDeletion;

    [ObservableProperty]
    private AuthenticationApiClient.UserAccount? _user;

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private string _feedbackMessage = string.Empty;

    [ObservableProperty]
    private string _currentPassword = string.Empty;

    [ObservableProperty]
    private string _newPassword = string.Empty;

    [ObservableProperty]
    private string _newPasswordConfirmation = string.Empty;

    [ObservableProperty]
    private string _deletionPassword = string.Empty;

    public ProfilePageViewModel(
        AuthenticationApiClient authenticationApiClient,
        string accessToken,
        Func<Task> logout,
        Func<Task> logoutAfterDeletion)
        : base("Profil utilisateur", "Informations du compte et coordonnées personnelles")
    {
        _authenticationApiClient = authenticationApiClient;
        _accessToken = accessToken;
        _logout = logout;
        _logoutAfterDeletion = logoutAfterDeletion;
        _ = LoadProfileAsync();
    }

    public string Login => User?.Login ?? UnavailableValue;

    public string Name => User?.Name ?? UnavailableValue;

    public string FirstName => User is null ? UnavailableValue : User.FirstName ?? "—";

    public string Email => User is null ? UnavailableValue : User.Email ?? "—";

    public string Phone => User is null ? UnavailableValue : User.Phone ?? "—";

    public string UserId => User?.Id.ToString(CultureInfo.CurrentCulture) ?? UnavailableValue;

    public string AccountStatus => User?.StatusLabel ?? UnavailableValue;

    public string FailedLoginCount =>
        User?.FailedLoginAttempts.ToString(CultureInfo.CurrentCulture) ?? UnavailableValue;

    public string CreatedAt => User is null
        ? UnavailableValue
        : User.CreatedAt.ToLocalTime().ToString("g", CultureInfo.CurrentCulture);

    public string LastLoginAt => User is null
        ? UnavailableValue
        : User.LastLoginAt?.ToLocalTime().ToString("g", CultureInfo.CurrentCulture) ?? "Jamais";

    public string Roles => User?.RoleLabels ?? UnavailableValue;

    public bool HasFeedback => !string.IsNullOrWhiteSpace(FeedbackMessage);

    public bool IsNotLoading => !IsLoading;

    private string UnavailableValue => IsLoading ? "Chargement…" : "Indisponible";

    partial void OnUserChanged(AuthenticationApiClient.UserAccount? value)
    {
        NotifyUserProperties();
    }

    partial void OnIsLoadingChanged(bool value)
    {
        OnPropertyChanged(nameof(IsNotLoading));
        OnPropertyChanged(nameof(Login));
        OnPropertyChanged(nameof(Name));
        OnPropertyChanged(nameof(FirstName));
        OnPropertyChanged(nameof(Email));
        OnPropertyChanged(nameof(Phone));
        OnPropertyChanged(nameof(UserId));
        OnPropertyChanged(nameof(AccountStatus));
        OnPropertyChanged(nameof(FailedLoginCount));
        OnPropertyChanged(nameof(CreatedAt));
        OnPropertyChanged(nameof(LastLoginAt));
        OnPropertyChanged(nameof(Roles));
    }

    private void NotifyUserProperties()
    {
        OnPropertyChanged(nameof(Login));
        OnPropertyChanged(nameof(Name));
        OnPropertyChanged(nameof(FirstName));
        OnPropertyChanged(nameof(Email));
        OnPropertyChanged(nameof(Phone));
        OnPropertyChanged(nameof(UserId));
        OnPropertyChanged(nameof(AccountStatus));
        OnPropertyChanged(nameof(FailedLoginCount));
        OnPropertyChanged(nameof(CreatedAt));
        OnPropertyChanged(nameof(LastLoginAt));
        OnPropertyChanged(nameof(Roles));
    }

    partial void OnFeedbackMessageChanged(string value) =>
        OnPropertyChanged(nameof(HasFeedback));

    [RelayCommand]
    private Task Logout() => _logout();

    [RelayCommand]
    private async Task ChangePasswordAsync()
    {
        if (string.IsNullOrWhiteSpace(CurrentPassword)
            || NewPassword.Length is < 12 or > 256
            || !string.Equals(NewPassword, NewPasswordConfirmation, StringComparison.Ordinal))
        {
            FeedbackMessage =
                "Saisissez l’ancien mot de passe, un nouveau mot de passe d’au moins 12 caractères et la même confirmation.";
            return;
        }

        IsLoading = true;
        try
        {
            await _authenticationApiClient.ChangeOwnPasswordAsync(
                new AuthenticationApiClient.ChangePasswordRequest(
                    CurrentPassword, NewPassword, NewPasswordConfirmation),
                _accessToken);
            CurrentPassword = string.Empty;
            NewPassword = string.Empty;
            NewPasswordConfirmation = string.Empty;
            FeedbackMessage = "Votre mot de passe a été modifié.";
        }
        catch (Exception exception) when (exception is AuthenticationApiException
                                            or HttpRequestException
                                            or JsonException
                                            or InvalidDataException)
        {
            FeedbackMessage = $"Modification du mot de passe impossible : {exception.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private async Task RequestAccountDeletionAsync()
    {
        if (string.IsNullOrWhiteSpace(DeletionPassword))
        {
            FeedbackMessage = "Saisissez votre mot de passe pour confirmer la demande de suppression.";
            return;
        }

        IsLoading = true;
        try
        {
            await _authenticationApiClient.RequestOwnAccountDeletionAsync(
                DeletionPassword, _accessToken);
            FeedbackMessage = "Le compte est désactivé. Son anonymisation est programmée dans 30 jours.";
            DeletionPassword = string.Empty;
            await _logoutAfterDeletion();
        }
        catch (Exception exception) when (exception is AuthenticationApiException
                                            or HttpRequestException
                                            or JsonException
                                            or InvalidDataException)
        {
            FeedbackMessage = $"Demande de suppression impossible : {exception.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    private async Task LoadProfileAsync()
    {
        IsLoading = true;
        FeedbackMessage = string.Empty;
        try
        {
            User = await _authenticationApiClient.GetCurrentUserAsync(_accessToken);
        }
        catch (AuthenticationApiException exception)
        {
            FeedbackMessage = exception.Message;
        }
        catch (HttpRequestException)
        {
            FeedbackMessage = "Impossible de charger le profil : vérifiez la connexion à l’API.";
        }
        catch (JsonException)
        {
            FeedbackMessage = "La réponse de l’API est invalide.";
        }
        catch (InvalidDataException)
        {
            FeedbackMessage = "La réponse de l’API est incomplète.";
        }
        finally
        {
            IsLoading = false;
        }
    }
}
