using Prism.Mvvm;

namespace HangRuiWpfApp.ViewModels
{
    public class ParameterSettingsViewModel : BindableBase
    {
        private string _title = "参数设置";
        private bool _autoSaveEnabled = true;
        private int _sampleInterval = 500;

        public string Title
        {
            get => _title;
            set => SetProperty(ref _title, value);
        }

        public bool AutoSaveEnabled
        {
            get => _autoSaveEnabled;
            set => SetProperty(ref _autoSaveEnabled, value);
        }

        public int SampleInterval
        {
            get => _sampleInterval;
            set => SetProperty(ref _sampleInterval, value);
        }
    }
}
