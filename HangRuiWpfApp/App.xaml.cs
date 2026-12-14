using HangRuiWpfApp.ViewModels;
using HangRuiWpfApp.Views;
using Prism.DryIoc;
using Prism.Ioc;
using Prism.Mvvm;
using System.Windows;

namespace HangRuiWpfApp
{
    public partial class App : PrismApplication
    {
        protected override Window CreateShell()
        {
            return Container.Resolve<MainWindow>();
        }

        protected override void ConfigureViewModelLocator()
        {
            base.ConfigureViewModelLocator();

            ViewModelLocationProvider.Register<MainWindow, MainWindowViewModel>();
            ViewModelLocationProvider.Register<HomeView, HomeViewModel>();
            ViewModelLocationProvider.Register<ParameterSettingsView, ParameterSettingsViewModel>();
        }

        protected override void RegisterTypes(IContainerRegistry containerRegistry)
        {
            containerRegistry.RegisterForNavigation<HomeView, HomeViewModel>();
            containerRegistry.RegisterForNavigation<ParameterSettingsView, ParameterSettingsViewModel>();
        }
    }
}
