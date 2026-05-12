using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Xamarin.Forms;

namespace VDEM.Mobile.Helpers
{
    public class SelectedIndexToColorConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values == null || values.Length < 2)
                return Color.LightGray;

            bool isEnabled = values[0] is bool b && b;
            int selectedIndex = values[1] is int i ? i : -1;

            if (!isEnabled)
                return Color.LightGray;

            return selectedIndex > 0 ? Color.White : Color.LightYellow;
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
