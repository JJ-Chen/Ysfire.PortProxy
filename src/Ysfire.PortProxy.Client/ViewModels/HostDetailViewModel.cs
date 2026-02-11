using Ysfire.PortProxy.Domains.Hosts;
using Ysfire.PortProxy.Shared;
using Ysfire.PortProxy.Views;

namespace Ysfire.PortProxy.ViewModels;

public class HostDetailViewModel : BindableBase, INavigationAware
{
    #region Fields

    private Host _host = new();

    private readonly IRegionManager _regionManager;
    private readonly IDialogService _dialogService;
    private readonly HostManager _hostManager;

    #endregion Fields

    #region Constructors

    public HostDetailViewModel(IRegionManager regionManager, IDialogService dialogService, HostManager hostManager)
    {
        _regionManager = regionManager;
        _dialogService = dialogService;
        _hostManager = hostManager;
        SubmitCommand = new DelegateCommand(Submit);
        CancelCommand = new DelegateCommand(Cancel);
    }

    #endregion Constructors

    #region Properties

    private string _alias;

    public string Alias
    {
        get { return _alias; }
        set { SetProperty(ref _alias, value); }
    }

    private string _ipAddress;

    public string IpAddress
    {
        get { return _ipAddress; }
        set { SetProperty(ref _ipAddress, value); }
    }

    private string _port;

    public string Port
    {
        get { return _port; }
        set { SetProperty(ref _port, value); }
    }

    private HostType _hostType;

    public HostType HostType
    {
        get { return _hostType; }
        set { SetProperty(ref _hostType, value); }
    }

    private bool _excecutable;

    public bool Executable
    {
        get { return _excecutable; }
        set { SetProperty(ref _excecutable, value); }
    }

    private string _pattern;

    public string Pattern
    {
        get { return _pattern; }
        set { SetProperty(ref _pattern, value); }
    }

    private HostType _selectedHostType;

    public HostType SelectedHostType
    {
        get { return _selectedHostType; }
        set { SetProperty(ref _selectedHostType, value); }
    }

    public DelegateCommand SubmitCommand { get; private set; }
    public DelegateCommand CancelCommand { get; private set; }

    #endregion Properties

    #region Public Methods

    public bool IsNavigationTarget(NavigationContext navigationContext) => true;

    public void OnNavigatedFrom(NavigationContext navigationContext)
    {
    }

    public void OnNavigatedTo(NavigationContext navigationContext)
    {
        _host = navigationContext.Parameters.GetValue<Host>("SelectedHost");

        Alias = _host.Alias;
        IpAddress = _host.IpAddress;
        Port = _host.Port.ToString();
        HostType = _host.HostType;
        Executable = _host.Executable;
        Pattern = _host.Pattern;
    }

    #endregion Public Methods

    #region Help Methods

    private void Submit()
    {
        try
        {
            var host = _hostManager.Create(_host.Id, IpAddress, Port, Alias, HostType, Executable, Pattern);
            var navParams = new NavigationParameters()
                {
                    { nameof(host), host }
                };
            _regionManager.RequestNavigate("ContentRegion", nameof(HostManageView), navParams);
        }
        catch (ArgumentException ex)
        {
            _dialogService.ShowMessageDialog(ex.Message, "参数错误");
        }
    }

    private void Cancel()
    {
        _regionManager.RequestNavigate("ContentRegion", nameof(HostManageView));
    }

    #endregion Help Methods
}