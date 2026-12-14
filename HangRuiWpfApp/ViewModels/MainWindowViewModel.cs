using HangRuiWpfApp.Views;
using Prism.Commands;
using Prism.Mvvm;
using Prism.Navigation;
using Prism.Navigation.Regions;
using System.Windows;

namespace HangRuiWpfApp.ViewModels
{
    public class MainWindowViewModel : BindableBase
    {
        private readonly IRegionManager _regionManager;
        private string _title = "HangRui WPF";

        public string Title
        {
            get => _title;
            set => SetProperty(ref _title, value);
        }

        public DelegateCommand NavigateHomeCommand { get; }

        public DelegateCommand NavigateParameterSettingsCommand { get; }

        public MainWindowViewModel(IRegionManager regionManager)
        {
            _regionManager = regionManager;
            NavigateHomeCommand = new DelegateCommand(NavigateHome);
            NavigateParameterSettingsCommand = new DelegateCommand(NavigateParameterSettings);
        }

        private void NavigateHome()
        {
            NavigateTo(nameof(HomeView), "导航到 Home 页面失败。");
        }

        private void NavigateParameterSettings()
        {
            NavigateTo(nameof(ParameterSettingsView), "导航到参数设置页面失败。");
        }

        private void NavigateTo(string viewName, string errorMessage)
        {
            _regionManager.RequestNavigate("ContentRegion", viewName, result =>
            {
                if (!result.Success)
                {
                    MessageBox.Show(result.Exception?.Message ?? errorMessage);
                }
            });
        }
    }
}
