using Ysfire.PortProxy.Views;

namespace Ysfire.PortProxy.Shared;

public static class DialogExtentions
{
    public static void ShowMessageDialog(this IDialogService dialogService, string message, string title = "提示", Action<IDialogResult> callback = null)
    {
        var param = new DialogParameters
        {
            { "Title", title },
            { "Message", message },
        };
        dialogService.ShowDialog(nameof(MessageDialog), param, callback);
    }

    public static void ShowConfirmDialog(this IDialogService dialogService, string message, string title = "确认提示", Action<IDialogResult> callback = null)
    {
        var param = new DialogParameters
        {
            { "Title", title },
            { "Message", message },
        };
        dialogService.ShowDialog(nameof(ConfirmDialog), param, callback);
    }
}