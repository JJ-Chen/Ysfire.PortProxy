using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using Ysfire.PortProxy.Domains.Hosts;
using Ysfire.PortProxy.Domains.Settings;
using Ysfire.PortProxy.Shared;

namespace Ysfire.PortProxy.ViewModels;

public class ConnectViewModel : BindableBase, INavigationAware
{
    private readonly IDialogService _dialogService;

    #region Fields

    private readonly HostManager _hostManager;
    private readonly SettingManager _settingManager;

    #endregion Fields

    #region Constructors

    public ConnectViewModel(IDialogService dialogService, HostManager hostManager, SettingManager settingManager)
    {
        _dialogService = dialogService;
        _hostManager = hostManager;
        _settingManager = settingManager;

        ConnectCommand = new DelegateCommand(ConnectAsync);
        SearchCommand = new DelegateCommand<Key?>(Search);
        CopyCommand = new DelegateCommand(CopyReturnMessage);
        GetHostSource();
    }

    #endregion Constructors

    #region Properties

    private string _searchText;

    public string SearchText
    {
        get { return _searchText; }
        set { SetProperty(ref _searchText, value); }
    }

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

    private bool _isCbxDropDownOpen;

    public bool IsCbxDropDownOpen
    {
        get { return _isCbxDropDownOpen; }
        set { SetProperty(ref _isCbxDropDownOpen, value); }
    }

    private string _returnMessage;

    public string ReturnMessage
    {
        get { return _returnMessage; }
        set { SetProperty(ref _returnMessage, value); }
    }

    private Visibility _returnMessageVisibility = Visibility.Collapsed;

    public Visibility ReturnMessageVisibility
    {
        get { return _returnMessageVisibility; }
        set { SetProperty(ref _returnMessageVisibility, value); }
    }

    private Visibility _loadingVisibility = Visibility.Collapsed;

    public Visibility LoadingVisibility
    {
        get { return _loadingVisibility; }
        set { SetProperty(ref _loadingVisibility, value); }
    }

    #endregion Properties

    #region Commands

    public DelegateCommand<Key?> SearchCommand { get; private set; }
    public DelegateCommand ConnectCommand { get; private set; }
    public DelegateCommand CopyCommand { get; private set; }

    #endregion Commands

    #region Public Methods

    public bool IsNavigationTarget(NavigationContext navigationContext) => true;

    public void OnNavigatedFrom(NavigationContext navigationContext)
    {
    }

    public void OnNavigatedTo(NavigationContext navigationContext)
    {
        GetHostSource();
    }

    #endregion Public Methods

    #region Help Methods

    private void GetHostSource()
    {
        HostSource = new ObservableCollection<Host>();
        var hostList = _hostManager.GetList();

        if (!string.IsNullOrWhiteSpace(SearchText))
        {
            hostList = hostList.FindAll(host => host.ToString().ToLower().Contains(SearchText.Trim().ToLower()));
        }

        if (hostList != null && hostList.Count > 0)
        {
            HostSource.AddRange(hostList);
        }
    }

    private void Search(Key? key)
    {
        if (key is Key.Down or Key.Up) return;

        if (key == Key.Enter)
        {
            ConnectAsync();
            return;
        }

        GetHostSource();
        IsCbxDropDownOpen = true;
    }

    private async void ConnectAsync()
    {
        if (SelectedHost == null)
        {
            _dialogService.ShowMessageDialog("请先选择要进行连接的主机。");
            return;
        }

        ReturnMessageVisibility = Visibility.Collapsed;
        LoadingVisibility = Visibility.Visible;

        var setting = _settingManager.Get();
        var response = await _hostManager.RentAsync(SelectedHost);

        LoadingVisibility = Visibility.Collapsed;

        if (response.IsSuccess)
        {
            ReturnMessage = _hostManager.GetCommand(SelectedHost, setting.IpAddress, response.Data);
            ReturnMessageVisibility = Visibility.Visible;

            _hostManager.Connect(SelectedHost, setting.IpAddress, response.Data);
        }
        else
        {
            _dialogService.ShowMessageDialog(response.ErrorMessage, response.Data);
        }
    }

    private void CopyReturnMessage()
    {
        Clipboard.SetDataObject(ReturnMessage);
        _dialogService.ShowMessageDialog("复制成功!");
    }

    #endregion Help Methods
}