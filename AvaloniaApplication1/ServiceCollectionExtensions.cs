using Avalonia;
using AvaloniaApplication1.View;
using AvaloniaApplication1.ViewModel;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AvaloniaApplication1
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddViews(this IServiceCollection services)
        {
            // Register all views as singletons
            services.AddSingleton<MainWindow>();
            services.AddSingleton<HomeView>();
            services.AddSingleton<SettingView>();

            return services;
        }
        public static IServiceCollection AddViewModels(this IServiceCollection services)
        {
            // Register all view models as singletons
            services.AddSingleton<MainWindowViewModel>();
            services.AddSingleton<HomeViewModel>();
            services.AddSingleton<SettingViewModel>();

            return services;
        }
        public static IServiceCollection AddServices(this IServiceCollection services)
        {
            services.AddSingleton<INavigationService, NavigationService>();
            return services;
        }


    }
}
