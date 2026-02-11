using Microsoft.Xaml.Behaviors;
using System.Windows;
using System.Windows.Controls;

namespace Ysfire.PortProxy.Shared;

public class PasswordBoxBehavior : Behavior<PasswordBox>
{
    protected override void OnAttached()
    {
        base.OnAttached();

        AssociatedObject.PasswordChanged += OnPasswordChanged;
    }

    protected override void OnDetaching()
    {
        base.OnDetaching();

        AssociatedObject.PasswordChanged -= OnPasswordChanged;
    }

    private static void OnPasswordChanged(object sender, RoutedEventArgs e)
    {
        PasswordBox box = sender as PasswordBox;
        string password = PasswordBoxExtention.GetPassword(box);

        if (box != null && box.Password != password)
        {
            PasswordBoxExtention.SetPassword(box, box.Password);
        }
    }
}