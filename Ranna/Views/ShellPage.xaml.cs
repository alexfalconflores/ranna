using Ranna.ViewModels;
using Windows.ApplicationModel.Core;
using Windows.UI;
using Windows.UI.Core;
using Windows.UI.ViewManagement;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;

// The Blank Page item template is documented at https://go.microsoft.com/fwlink/?LinkId=234238

namespace Ranna.Views
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class ShellPage : Page
    {
        public ShellViewModel ViewModel { get; } = new ShellViewModel();
        public ShellPage()
        {
            this.InitializeComponent();
            InitializeTitleBar();
            ViewModel.Initialize(shellFrame, KeyboardAccelerators);
            CoreWindow.GetForCurrentThread().PointerPressed += ViewModel.PointerPressed;
        }

        private void InitializeTitleBar()
        {
            var coreTitleBar = CoreApplication.GetCurrentView().TitleBar;
            coreTitleBar.ExtendViewIntoTitleBar = true;
            var titleBar = ApplicationView.GetForCurrentView().TitleBar;
            titleBar.BackgroundColor = Colors.Transparent;
            titleBar.ButtonBackgroundColor = Colors.Transparent;
            Window.Current.SetTitleBar(AppTitleBar);
            coreTitleBar.LayoutMetricsChanged += (s, e) =>
            {
                RightTitleBarMarginColumn.Width = new GridLength(coreTitleBar.SystemOverlayRightInset);
                RightMarginColumn.Width = new GridLength(coreTitleBar.SystemOverlayRightInset);
            };
            Window.Current.Activated += (s, e) =>
            {
                AppTitleBar.Opacity = e.WindowActivationState != CoreWindowActivationState.Deactivated ? 1 : 0.5;
            };
        }
    }
}
