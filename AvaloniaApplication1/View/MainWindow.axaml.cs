using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using AvaloniaApplication1.ViewModel;
using Microsoft.Extensions.DependencyInjection;

namespace AvaloniaApplication1.View;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        //var mainWindowModel = Program.ServiceProvider?.GetRequiredService<MainWindowViewModel>();
        //this.DataContext = mainWindowModel;
    }
}