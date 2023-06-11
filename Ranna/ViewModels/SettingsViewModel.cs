using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Ranna.Helpers;
using Ranna.Services;
using System;
using System.Threading.Tasks;
using Windows.ApplicationModel;
using Windows.System;
using Windows.UI.Xaml;

namespace Ranna.ViewModels
{
    // TODO: Add other settings as necessary. For help see https://github.com/microsoft/TemplateStudio/blob/main/docs/UWP/pages/settings.md
    public partial class SettingsViewModel : ObservableObject
    {
        private readonly Package package = Package.Current;
        private readonly PackageId packageId;

        [ObservableProperty]
        private ElementTheme elementTheme = ThemeSelectorService.Theme;

        [ObservableProperty]
        private string versionDescription;

        [ObservableProperty]
        private string appDisplayName;

        [ObservableProperty]
        private ProcessorArchitecture appArchitecture;

        //private ICommand _switchThemeCommand;

        //public ICommand SwitchThemeCommand
        //{
        //    get
        //    {
        //        if (_switchThemeCommand == null)
        //        {
        //            _switchThemeCommand = new RelayCommand<ElementTheme>(
        //                async (param) =>
        //                {
        //                    ElementTheme = param;
        //                    await ThemeSelectorService.SetThemeAsync(param);
        //                });
        //        }

        //        return _switchThemeCommand;
        //    }
        //}

        [RelayCommand]
        private async void SwitchTheme(ElementTheme elementTheme)
        {
            ElementTheme = elementTheme;
            await ThemeSelectorService.SetThemeAsync(elementTheme);
        }

        [RelayCommand]
        private async void RateAndReview() =>
            _ = await Launcher.LaunchUriAsync(new Uri("ms-windows-store://review/?ProductId=9MTCSJS9G777"));

        [RelayCommand]
        private async void MyApps() =>
            _ = await Launcher.LaunchUriAsync(new Uri("ms-windows-store://publisher/?name=Alex Falcon Flores"));

        public SettingsViewModel()
        {
            packageId = package.Id;
        }

        public async Task InitializeAsync()
        {
            GetAppDisplayName();
            GetVersionDescription();
            GetProcesorArchitecture();
            await Task.CompletedTask;
        }
        private void GetAppDisplayName()
        {
            AppDisplayName = "AppDisplayName".GetLocalized();
        }

        private void GetVersionDescription()
        {
            PackageVersion version = packageId.Version;

            VersionDescription = $"{version.Major}.{version.Minor}.{version.Build}.{version.Revision}";
        }

        private void GetProcesorArchitecture()
        {
            AppArchitecture = packageId.Architecture;
        }
    }
}
