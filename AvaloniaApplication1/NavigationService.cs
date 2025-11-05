using AvaloniaApplication1.ViewModel;
using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AvaloniaApplication1
{
    public partial class NavigationService : ObservableObject, INavigationService
    {
        [ObservableProperty]
        private ViewModelBase _currentViewModel;// = new HomeViewModel();


        private readonly IServiceProvider _serviceProvider;
        public NavigationService(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
            NavigateTo<HomeViewModel>();
        }
       
        public void NavigateTo<T>()where T:ViewModelBase {
            var viewModel = _serviceProvider.GetRequiredService<T>();
            CurrentViewModel = viewModel;
        }
    }

}
