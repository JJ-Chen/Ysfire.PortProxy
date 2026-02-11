using System.Globalization;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;

namespace Ysfire.PortProxy.Shared;

public class ListBoxItemBackgroundConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        ListBoxItem item = (ListBoxItem)value;
        ListBox? listView = ItemsControl.ItemsControlFromItemContainer(item) as ListBox;

        // Get the index of a ListViewItem
        int index = listView.ItemContainerGenerator.IndexFromContainer(item);

        if (index % 2 == 0)
        {
            return new SolidColorBrush(Colors.White);
        }
        else
        {
            return new SolidColorBrush(Color.FromRgb(250, 229, 229));
        }
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return null;
    }
}