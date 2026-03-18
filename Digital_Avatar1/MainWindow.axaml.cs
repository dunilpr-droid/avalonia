using Avalonia.Controls;
using Avalonia.Interactivity;

namespace Digital_Avatar1;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void HandleShowSecret(object? sender, RoutedEventArgs e)
    {
        SecretInfo.IsVisible = true;
    }

    private void HandleExit(object? sender, RoutedEventArgs e)
    {
        this.Close();
    }
}