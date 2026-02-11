using System.Collections.ObjectModel;
using Ysfire.PortProxy.Domains.Hosts;
using Ysfire.PortProxy.Shared;
using Ysfire.PortProxy.Views;

namespace Ysfire.PortProxy.ViewModels;

public class HostManageViewModel : BindableBase, INavigationAware
{
    /// <summary>
    /// 详情页操作
    /// </summary>
    private enum OperateState
    {
        None = 0,
        Add,
        Update
    }

    #region Fields

    private readonly IRegionManager _regionManager;
    private readonly IDialogService _dialogService;
    private readonly HostManager _hostManager;
    private OperateState _operateState = OperateState.None;

    #endregion Fields

    #region Constructors

    public HostManageViewModel(IRegionManager regionManager, IDialogService dialogService, HostManager hostManager)
    {
        _regionManager = regionManager;
        _dialogService = dialogService;
        _hostManager = hostManager;

        AddCommand = new DelegateCommand(Add);
        SearchCommand = new DelegateCommand(GetHostSource);
        SelectHostCommand = new DelegateCommand(OnSelectHost);
        DeleteCommand = new DelegateCommand(Delete);
    }

    #endregion Constructors

    #region Properties

    private ObservableCollection<Host> _hostSource = new();

    public ObservableCollection<Host> HostSource
    {
        get { return _hostSource; }
        set { SetProperty(ref _hostSource, value); }
    }

    private Host _selectedHost;

    public Host SelectedHost
    {
        get { return _selectedHost; }
        set { SetProperty(ref _selectedHost, value); }
    }

    private int _selectedHostIndex = -1;

    public int SelectedHostIndex
    {
        get { return _selectedHostIndex; }
        set { SetProperty(ref _selectedHostIndex, value); }
    }

    private string _searchText;

    public string SearchText
    {
        get { return _searchText; }
        set { SetProperty(ref _searchText, value); }
    }

    public DelegateCommand SelectHostCommand { get; set; }
    public DelegateCommand SearchCommand { get; set; }
    public DelegateCommand AddCommand { get; set; }
    public DelegateCommand DeleteCommand { get; set; }

    #endregion Properties

    #region Public Methods

    public bool IsNavigationTarget(NavigationContext navigationContext) => true;

    public void OnNavigatedFrom(NavigationContext navigationContext)
    {
    }

    public void OnNavigatedTo(NavigationContext navigationContext)
    {
        if (navigationContext.Parameters.TryGetValue("host", out Host host))
        {
            switch (_operateState)
            {
                case OperateState.Add: _hostManager.Add(host); break;
                case OperateState.Update: _hostManager.Update(host); break;
                default: break;
            }
            _dialogService.ShowMessageDialog("保存成功。");
        }
        Refresh();
    }

    #endregion Public Methods

    #region Help Methods

    private void Add()
    {
        _operateState = OperateState.Add;
        var newHost = _hostManager.Create();
        var navParams = new NavigationParameters()
            {
                { nameof(SelectedHost), newHost }
            };
        _regionManager.RequestNavigate(PortProxyClientConsts.HOST_DETAIL_REGION, nameof(HostDetailView), navParams);
    }

    private void Refresh()
    {
        _regionManager.RequestNavigate(PortProxyClientConsts.HOST_DETAIL_REGION, nameof(EmptyView));

        //SearchText = string.Empty;
        Task.Run(async () =>
        {
            await Task.Delay(100);
            GetHostSource();
        });
    }

    private void GetHostSource()
    {
        HostSource = new ObservableCollection<Host>();
        var hostList = _hostManager.GetList();

        if (!string.IsNullOrWhiteSpace(SearchText))
        {
            hostList = hostList.FindAll(host => host.ToString().Contains(SearchText.Trim(), StringComparison.CurrentCultureIgnoreCase));
        }

        if (hostList != null && hostList.Count > 0)
        {
            HostSource.AddRange(hostList);
        }
    }

    private void OnSelectHost()
    {
        if (SelectedHost == null) return;

        _operateState = OperateState.Update;
        var host = SelectedHost;
        var navParams = new NavigationParameters()
            {
                { nameof(SelectedHost), SelectedHost }
            };
        _regionManager.RequestNavigate(PortProxyClientConsts.HOST_DETAIL_REGION, nameof(HostDetailView), navParams);
    }

    private void Delete()
    {
        if (SelectedHost == null)
        {
            _dialogService.ShowMessageDialog("请选择需要进行删除的主机。");
            return;
        }

        _dialogService.ShowConfirmDialog($"确认删除主机【{SelectedHost}】?", "主机删除确认", arg =>
        {
            if (arg.Result == ButtonResult.OK)
            {
                _hostManager.Remove(SelectedHost);
                _dialogService.ShowMessageDialog("删除成功!");
                Refresh();
            }
        });
    }

    #endregion Help Methods
}