using System;

using Ranna.ViewModels;

using Windows.UI.Xaml.Controls;

namespace Ranna.Views
{
    public sealed partial class MainPage : Page
    {
        public MainViewModel ViewModel { get; } = new MainViewModel();

        public MainPage()
        {
            InitializeComponent();
        }
    }
}
