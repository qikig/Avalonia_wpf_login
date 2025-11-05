using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using AvaloniaApplication1.ViewModel;

namespace AvaloniaApplication1.View;

public partial class HomeView : UserControl
{
    public HomeView()
    {
        InitializeComponent();
        //this.DataContext = new HomeViewModel();
    }
}