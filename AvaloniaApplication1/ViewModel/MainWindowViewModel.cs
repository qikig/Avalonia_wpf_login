using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace AvaloniaApplication1.ViewModel
{
    public partial class MainWindowViewModel : ViewModelBase
    {
         private readonly INavigationService _navigationService;

        [ObservableProperty] public ViewModelBase _currentPage;// = new HomeViewModel();

        [ObservableProperty] public bool _isPaneOpen = true;

        [ObservableProperty] public ListItemTemplate? _selectedListItem;


        public MainWindowViewModel(INavigationService navigationService)
        {
            _navigationService = navigationService;
            CurrentPage = _navigationService.CurrentViewModel;
            ((NavigationService)_navigationService).PropertyChanged += (_, args) =>
            {
                if (args.PropertyName == nameof(INavigationService.CurrentViewModel))
                {
                    CurrentPage = _navigationService.CurrentViewModel;
                }

            };

        }
        public ObservableCollection<ListItemTemplate> Items { get; } = new()
    {
        new ListItemTemplate(typeof(HomeViewModel), "HomeIcon", "主页"),
        new ListItemTemplate(typeof(SettingViewModel), "SettingIcon", "设置")
    };
        partial void OnSelectedListItemChanged(ListItemTemplate? value)
        {
            if (value is null) return;
            var name = value.ModelType.FullName!;

            var type = Type.GetType(name);
           // var view =(ViewModelBase)Program.ServiceProvider?.GetService(type);

            // _navigationService.NavigateTo<view.GetType()>();
            var instance = Activator.CreateInstance(type);
            if (instance is null) return;
            CurrentPage =(ViewModelBase)instance;

           // _navigationService.NavigateTo<HomeViewModel>();// 
            
        }
        [RelayCommand]
        private void TriggerPane()
        {
            IsPaneOpen = !IsPaneOpen;
        }

        //[RelayCommand]
        //private void HomePane()
        //{
        //    _navigationService.NavigateTo<HomeViewModel>();
        //    CurrentPage = _navigationService.CurrentViewModel;
        //}
    }
    public class ListItemTemplate
    {
        public ListItemTemplate(Type type, string iconKey, string name)
        {
            ModelType = type;
            Label = name;
            // Label = type.Name.Replace("ViewModel", "");  
            Label = type.Name.Replace("ViewModel", "");
            Application.Current!.TryFindResource(iconKey, out var res);
            ListItemIcon = (StreamGeometry)res!;
        }
        public string Label { get; }
        public Type ModelType { get; }
        public StreamGeometry ListItemIcon { get; }
    }
}
