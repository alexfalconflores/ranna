using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Ranna.Helpers;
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
                ValidateInfoBarError("InfoBar_Error_Message_IsNaN".GetLocalized());
            }
            if (MinorNumber > MajorNumber)
            {
                ValidateInfoBarError("InfoBar_Error_Message_Less".GetLocalized());
            }
            if (MinorNumber == MajorNumber)
            {
                ValidateInfoBarError("infoBar_Error_Message_Equals".GetLocalized());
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
            {
                InfoBarIsOpen = true;
            }
            InfoBarMessage = message;
        }
    }
}
