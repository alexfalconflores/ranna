using Microsoft.Toolkit.Uwp;
using Microsoft.Toolkit.Uwp.Notifications;
using System;
using Windows.UI.Notifications;

namespace Ranna.Services;

internal partial class ToastNotificationsService
{
    public void ShowToastNotificationSample()
    {
        // Create the toast content
        // More about the Launch property at https://docs.microsoft.com/dotnet/api/microsoft.toolkit.uwp.notifications.toastcontent
        // More about Toast Buttons at https://docs.microsoft.com/dotnet/api/microsoft.toolkit.uwp.notifications.toastbutton
        // TODO: Set a unique identifier for this notification within the notification group. (optional)
        // More details at https://docs.microsoft.com/uwp/api/windows.ui.notifications.toastnotification.tag
        var content = new ToastContentBuilder()
            .AddArgument("launch", "ToastContentActivationParams")
            .AddText("Sample Toast Notification")
            .AddText(@"Click OK to see how activation from a toast notification can be handled in the ToastNotificationService.")
            .AddButton("Ok", ToastActivationType.Foreground, "ToastButtonActivationArguments")
            .AddButton(new ToastButtonDismiss("Cancel"))
            .GetToastContent();
        // Add the content to the toast
        var toast = new ToastNotification(content.GetXml())
        {
            Tag = "ToastTag"
        };
        // And show the toast
        ShowToastNotification(toast);
    }

    public void ShowErrorToastNotification(string message)
    {
        // Create the toast content
        var content = new ToastContentBuilder()
            .AddAppLogoOverride(new Uri("ms-appx:///Assets/AppLogo.svg"))
            .AddText("ToastNotificationError_Title".GetLocalized(), AdaptiveTextStyle.Title, true, null, null, AdaptiveTextAlign.Auto)
            .AddText(message, AdaptiveTextStyle.Body, true, null, null, AdaptiveTextAlign.Auto)
            .GetToastContent();
        var toast = new ToastNotification(content.GetXml())
        {
            Tag = "ErrorTag"
        };

        ShowToastNotification(toast);
    }
}
