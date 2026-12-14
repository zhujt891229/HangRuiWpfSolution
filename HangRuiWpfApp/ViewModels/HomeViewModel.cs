using Prism.Mvvm;

namespace HangRuiWpfApp.ViewModels
{
    public class HomeViewModel : BindableBase
    {
        private string _message = "欢迎使用 Prism";

        public string Message
        {
            get => _message;
            set => SetProperty(ref _message, value);
        }
    }
}
