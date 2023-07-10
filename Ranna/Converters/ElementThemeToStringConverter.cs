using Microsoft.Toolkit.Uwp;
using System;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Data;

namespace Ranna.Converters
{
    internal class ElementThemeToStringConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, string language) =>
            value switch
            {
                ElementTheme.Default => "Settings_Theme_Default/Content".GetLocalized(),
                ElementTheme.Light => "Settings_Theme_Light/Content".GetLocalized(),
                ElementTheme.Dark => "Settings_Theme_Dark/Content".GetLocalized(),
                _ => null,
            };


        public object ConvertBack(object value, Type targetType, object parameter, string language) =>
            throw new NotImplementedException();
    }
}
