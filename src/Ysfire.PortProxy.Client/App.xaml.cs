using System.Windows;
using Ysfire.PortProxy.Domains.Hosts;
using Ysfire.PortProxy.Domains.Settings;
using Ysfire.PortProxy.Repositories.Hosts;
using Ysfire.PortProxy.Tcp;
using Ysfire.PortProxy.Views;
using DialogWindow = Ysfire.PortProxy.Views.DialogWindow;

namespace Ysfire.PortProxy;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App
{
    protected override Window CreateShell()
    {
        return Container.Resolve<MainWindow>();
    }

    //protected override Window CreateShell()
    //{
    //    var w = Container.Resolve<MainWindow>();
    //    w.Loaded += (_, _) => System.Diagnostics.Debug.WriteLine("MainWindow Loaded");
    //    w.Show(); // 临时：验证是否能显示
    //    return w;
    //}

    protected override void RegisterTypes(IContainerRegistry containerRegistry)
    {
        RegisterService(containerRegistry);
        RegisterView(containerRegistry);
        RegisterNavigation(containerRegistry);
        RegisterDialog(containerRegistry);
    }

    private void RegisterService(IContainerRegistry containerRegistry)
    {
        containerRegistry.RegisterSingleton<IHostRepository, HostJsonFileRepository>();
        containerRegistry.RegisterSingleton<HostManager>();
        containerRegistry.RegisterSingleton<SettingManager>();
        containerRegistry.RegisterSingleton<TcpClientService>();
    }

    private void RegisterView(IContainerRegistry containerRegistry)
    {
        containerRegistry.Register<ConnectView>();
    }

    private void RegisterNavigation(IContainerRegistry containerRegistry)
    {
        containerRegistry.RegisterForNavigation<ConnectView>();
        containerRegistry.RegisterForNavigation<HostManageView>();
        containerRegistry.RegisterForNavigation<SettingView>();
        containerRegistry.RegisterForNavigation<HostDetailView>();
        containerRegistry.RegisterForNavigation<EmptyView>();
    }

    private void RegisterDialog(IContainerRegistry containerRegistry)
    {
        containerRegistry.RegisterDialogWindow<DialogWindow>();
        containerRegistry.RegisterDialog<MessageDialog>();
        containerRegistry.RegisterDialog<ConfirmDialog>();
        containerRegistry.RegisterDialog<ChangePasswordDialog>();
    }
}