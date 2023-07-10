using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Toolkit.Uwp;
using Ranna.Core.Helpers;
using Ranna.Services;
using System;

namespace Ranna.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        [ObservableProperty]
        private double minorNumber = 0;

        [ObservableProperty]
        private double majorNumber = 1;

        [ObservableProperty]
        private int randomNumber = 0;

        [ObservableProperty]
        private bool infoBarIsOpen = false;

        [ObservableProperty]
        private string infoBarMessage;

        public MainViewModel()
        {
        }

        [RelayCommand]
        private void GenerateRandomNumber()
        {
            if (double.IsNaN(MinorNumber) || double.IsNaN(MajorNumber))
            {
                var errorNaN = "InfoBar_Error_Message_IsNaN".GetLocalized();
                ValidateInfoBarError(errorNaN);
                Singleton<ToastNotificationsService>.Instance.ShowErrorToastNotification(errorNaN);
            }
            if (MinorNumber > MajorNumber)
            {
                var errorLess = "InfoBar_Error_Message_Less".GetLocalized();
                ValidateInfoBarError(errorLess);
                Singleton<ToastNotificationsService>.Instance.ShowErrorToastNotification(errorLess);
            }
            if (MinorNumber == MajorNumber)
            {
                var errorEquals = "InfoBar_Error_Message_Equals".GetLocalized();
                ValidateInfoBarError(errorEquals);
                Singleton<ToastNotificationsService>.Instance.ShowErrorToastNotification(errorEquals);
            }
            if (MinorNumber < MajorNumber)
            {
                Random random = new();
                RandomNumber = random.Next((int)MinorNumber, (int)MajorNumber + 1);
            }
        }

        private void ValidateInfoBarError(string message)
        {
            if (InfoBarIsOpen == false)
                InfoBarIsOpen = true;
            InfoBarMessage = message;
        }
    }
}
