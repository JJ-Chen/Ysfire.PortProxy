using System.Windows;
using System.Windows.Controls;

namespace Ysfire.PortProxy.Shared;

public static class PasswordBoxExtention
{
    public static readonly DependencyProperty _passwordProperty =
        DependencyProperty.RegisterAttached("Password",
                                            typeof(string),
                                            typeof(PasswordBoxExtention),
                                            new PropertyMetadata(string.Empty, OnPasswordPropertyChanged));

    public static string GetPassword(DependencyObject obj)
    {
        return (string)obj.GetValue(_passwordProperty);
    }

    public static void SetPassword(DependencyObject obj, string value)
    {
        obj.SetValue(_passwordProperty, value);
    }

    private static void OnPasswordPropertyChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
    {
        string password = (string)e.NewValue;

        if (sender is PasswordBox box && box.Password != password)
        {
            box.Password = password;
        }
    }
}