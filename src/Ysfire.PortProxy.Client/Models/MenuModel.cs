using Ysfire.PortProxy.Shared;

namespace Ysfire.PortProxy.Models;

public class MenuModel
{
    public MenuModel(string title, MenuEnum menuEnum = MenuEnum.None, string? imageSource = null)
    {
        Title = title;
        ImageSource = imageSource;
        MenuEnum = menuEnum;
    }

    public string Title { get; set; }
    public MenuEnum MenuEnum { get; set; }
    public string ImageSource { get; set; }
}