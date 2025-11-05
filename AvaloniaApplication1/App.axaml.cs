using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Controls.Templates;
using Avalonia.Markup.Xaml;
using AvaloniaApplication1.View;
using AvaloniaApplication1.ViewModel;
using Microsoft.Extensions.DependencyInjection;

namespace AvaloniaApplication1
{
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
                var mainWindow = Program.ServiceProvider?.GetRequiredService<MainWindow>();
                var mainWindowModel = Program.ServiceProvider?.GetRequiredService<MainWindowViewModel>();

                if (mainWindow != null && mainWindowModel != null)
                {
                    mainWindow.DataContext = mainWindowModel;

                    desktop.MainWindow = mainWindow;

                }
               // desktop.MainWindow = new MainWindow();
                //AvaloniaLocator.CurrentMutable.Register(() => new HomeViewModel(), typeof(HomeViewModel));
                //Locator.CurrentMutable.Register(() => new ViewLocator(), typeof(IDataTemplate));
            }

            base.OnFrameworkInitializationCompleted();
        }
    }
}