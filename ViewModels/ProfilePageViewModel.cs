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

    [ObservableProperty]
    private AuthenticationApiClient.UserAccount? _user;

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private string _feedbackMessage = string.Empty;

    public ProfilePageViewModel(
        AuthenticationApiClient authenticationApiClient,
        string accessToken,
        Func<Task> logout)
        : base("Profil utilisateur", "Informations du compte et coordonnées personnelles")
    {
        _authenticationApiClient = authenticationApiClient;
        _accessToken = accessToken;
        _logout = logout;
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

    private string UnavailableValue => IsLoading ? "Chargement…" : "Indisponible";

    partial void OnUserChanged(AuthenticationApiClient.UserAccount? value)
    {
        NotifyUserProperties();
    }

    partial void OnIsLoadingChanged(bool value)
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
