using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Stage.Services;
using Stage.ViewModels;
using Stage.Views;

namespace Stage;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            #if DEBUG
            var databaseConnection = new DevelopmentDatabaseConnection();
            desktop.Exit += (_, _) => databaseConnection.Dispose();
            var mainViewModel = new MainViewModel(databaseConnection);
            #else
            var mainViewModel = new MainViewModel();
            #endif

            desktop.MainWindow = new MainWindow
            {
                DataContext = mainViewModel,
            };
        }

        base.OnFrameworkInitializationCompleted();
    }
}