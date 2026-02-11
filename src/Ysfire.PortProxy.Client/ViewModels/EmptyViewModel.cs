namespace Ysfire.PortProxy.ViewModels;

public class EmptyViewModel : BindableBase, INavigationAware
{
    public EmptyViewModel()
    {
    }

    public bool IsNavigationTarget(NavigationContext navigationContext) => true;

    public void OnNavigatedFrom(NavigationContext navigationContext)
    {
    }

    public void OnNavigatedTo(NavigationContext navigationContext)
    {
    }
}