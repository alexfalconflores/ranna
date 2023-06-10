using Microsoft.Toolkit.Mvvm.ComponentModel;
using Microsoft.Toolkit.Mvvm.Input;
using Ranna.Services;
using System.Collections.Generic;
using System.Windows.Input;
using Windows.System;
using Windows.UI.Core;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Input;

namespace Ranna.ViewModels
{
    public class ShellViewModel : ObservableObject
    {
        private readonly KeyboardAccelerator _altLeftKeyboardAccelerator = BuildKeyboardAccelerator(VirtualKey.Left, VirtualKeyModifiers.Menu);
        private IList<KeyboardAccelerator> _keyboardAccelerators;
        private bool _isBackEnabled;
        public bool IsBackEnabled
        {
            get => _isBackEnabled;
            set => SetProperty(ref _isBackEnabled, value);
        }
        private bool _isBackButtonVisible;
        public bool IsBackButtonVisible
        {
            get => _isBackButtonVisible;
            set => SetProperty(ref _isBackButtonVisible, value);
        }

        private ICommand _loadedCommand;
        public ICommand LoadedCommand => _loadedCommand ?? (_loadedCommand = new RelayCommand(OnLoaded));
        private ICommand _pageViewsMainCommand;
        public ICommand PageViewsMainCommand => _pageViewsMainCommand ?? (_pageViewsMainCommand = new RelayCommand(OnPageViewsMain));
        private ICommand _pageViewsSettingsCommand;
        public ICommand PageViewsSettingsCommand => _pageViewsSettingsCommand ?? (_pageViewsSettingsCommand = new RelayCommand(OnPageViewsSettings));
        private ICommand _pageViewsBackCommand;
        public ICommand PageViewsBackCommand => _pageViewsBackCommand ?? (_pageViewsBackCommand = new RelayCommand(OnPageViewsBack));

        public ShellViewModel()
        {
        }

        public void Initialize(Frame shellFrame, IList<KeyboardAccelerator> keyboardAccelerators)
        {
            NavigationService.Frame = shellFrame;
            _keyboardAccelerators = keyboardAccelerators;
            NavigationService.Navigated += Frame_Navigated;
            NavigationService.NavigationFailed += Frame_NavigationFailed;
        }


        private void OnLoaded()
        {
            // Keyboard accelerators are added here to avoid showing 'Alt + left' tooltip on the page.
            // More info on tracking issue https://github.com/Microsoft/microsoft-ui-xaml/issues/8
            _keyboardAccelerators.Add(_altLeftKeyboardAccelerator);
        }

        private void OnPageViewsMain() => NavigationService.Navigate(typeof(Views.MainPage));
        private void OnPageViewsSettings() => NavigationService.Navigate(typeof(Views.SettingsPage));
        private void OnPageViewsBack() => NavigationService.GoBack();
        private void Frame_Navigated(object sender, Windows.UI.Xaml.Navigation.NavigationEventArgs e)
        {
            IsBackEnabled = NavigationService.CanGoBack;
            IsBackButtonVisible = IsBackEnabled;
        }

        private void Frame_NavigationFailed(object sender, Windows.UI.Xaml.Navigation.NavigationFailedEventArgs e)
        {
            throw e.Exception;
        }


        private static KeyboardAccelerator BuildKeyboardAccelerator(VirtualKey key, VirtualKeyModifiers? modifiers = null)
        {
            KeyboardAccelerator keyboardAccelerator = new() { Key = key };
            if (modifiers.HasValue)
            {
                keyboardAccelerator.Modifiers = modifiers.Value;
            }

            keyboardAccelerator.Invoked += OnKeyboardAcceleratorInvoked;
            return keyboardAccelerator;
        }

        private static void OnKeyboardAcceleratorInvoked(KeyboardAccelerator sender, KeyboardAcceleratorInvokedEventArgs args)
        {
            var result = NavigationService.GoBack();
            args.Handled = result;
        }

        public void PointerPressed(CoreWindow sender, PointerEventArgs args)
        {
            if (args.CurrentPoint.Properties.IsXButton1Pressed && NavigationService.CanGoBack)
            {
                var result = NavigationService.GoBack();
                args.Handled = result;
            }
        }
    }
}
