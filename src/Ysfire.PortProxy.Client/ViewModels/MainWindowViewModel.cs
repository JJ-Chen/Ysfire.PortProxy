using System.Collections.ObjectModel;
using Ysfire.PortProxy.Models;
using Ysfire.PortProxy.Shared;
using Ysfire.PortProxy.Views;

namespace Ysfire.PortProxy.ViewModels;

public class MainWindowViewModel : BindableBase
{
    #region Fields

    private readonly IRegionManager _regionManager;

    #endregion Fields

    #region Constructors

    public MainWindowViewModel(IRegionManager regionManager)
    {
        _regionManager = regionManager;
        Menus = new ObservableCollection<MenuModel>
            {
               new MenuModel("连接", MenuEnum.Connect, "/images/connect.png"),
               new MenuModel("主机管理", MenuEnum.HostManage, "/images/host.png"),
               new MenuModel("系统设置", MenuEnum.Setting, "/images/setting.png"),
            };
        ExecuteCommand = new DelegateCommand(Execute);
        _regionManager.RegisterViewWithRegion(PortProxyClientConsts.CONTENT_REGION, typeof(ConnectView));
    }

    #endregion Constructors

    #region Properties

    private ObservableCollection<MenuModel> _menus;

    public ObservableCollection<MenuModel> Menus
    {
        get { return _menus; }
        set { SetProperty(ref _menus, value); }
    }

    private MenuModel _selectedMenu;

    public MenuModel SelectedMenu
    {
        get { return _selectedMenu; }
        set { SetProperty(ref _selectedMenu, value); }
    }

    public DelegateCommand ExecuteCommand { get; private set; }

    #endregion Properties

    #region Methods

    private void Execute()
    {
        _regionManager.RequestNavigate(PortProxyClientConsts.CONTENT_REGION, $"{SelectedMenu.MenuEnum}View");
    }

    #endregion Methods
}