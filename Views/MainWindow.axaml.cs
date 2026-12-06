using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Stage.ViewModels;

namespace Stage.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        AddHandler(InputElement.KeyDownEvent, OnWindowKeyDown, RoutingStrategies.Tunnel);
    }

    private void OnWindowKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key != Key.K
            || (e.KeyModifiers & KeyModifiers.Control) == 0
            || (DataContext as MainViewModel)?.IsAuthenticated != true)
        {
            return;
        }

        GlobalSearchBox.Focus();
        e.Handled = true;
    }
}
