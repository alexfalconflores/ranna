using Ranna.ViewModels;
using Windows.UI.Core;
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
            ViewModel.Initialize(shellFrame, KeyboardAccelerators);
            CoreWindow.GetForCurrentThread().PointerPressed += ViewModel.PointerPressed;
        }

    }
}
