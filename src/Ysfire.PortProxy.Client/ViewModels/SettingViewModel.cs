using System.Windows;
using Ysfire.PortProxy.Domains.Settings;
using Ysfire.PortProxy.Shared;
using Ysfire.PortProxy.Tcp;
using Ysfire.PortProxy.Views;

namespace Ysfire.PortProxy.ViewModels;

public class SettingViewModel : BindableBase, IConfirmNavigationRequest
{
    #region Fields

    private readonly IDialogService _dialogService;
    private readonly SettingManager _settingManager;
    private readonly TcpClientService _tcpClientService;

    private Setting _setting;

    #endregion Fields

    #region Constructors

    public SettingViewModel(IDialogService dialogService, SettingManager settingManager, TcpClientService tcpClientService)
    {
        _dialogService = dialogService;
        _settingManager = settingManager;
        _tcpClientService = tcpClientService;

        ChangePasswordCommand = new DelegateCommand(ChangePassword);
        TestConnectCommand = new DelegateCommand(TestConnectAsync);
        TestCommand = new DelegateCommand(Test);
    }

    #endregion Constructors

    #region Properties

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

    private string _userName;

    public string UserName
    {
        get { return _userName; }
        set { SetProperty(ref _userName, value); }
    }

    private string _password;

    public string Password
    {
        get { return _password; }
        set { SetProperty(ref _password, value); }
    }

    private bool _isSavePassword;

    public bool IsSavePassword
    {
        get { return _isSavePassword; }
        set { SetProperty(ref _isSavePassword, value); }
    }

    private Visibility _loadingVisibility = Visibility.Collapsed;

    public Visibility LoadingVisibility
    {
        get { return _loadingVisibility; }
        set { SetProperty(ref _loadingVisibility, value); }
    }

    #endregion Properties

    #region Commands

    public DelegateCommand ChangePasswordCommand { get; set; }
    public DelegateCommand TestConnectCommand { get; set; }
    public DelegateCommand TestCommand { get; set; }

    #endregion Commands

    #region Public Methods

    public bool IsNavigationTarget(NavigationContext navigationContext) => true;

    public void OnNavigatedFrom(NavigationContext navigationContext)
    {
    }

    public void OnNavigatedTo(NavigationContext navigationContext)
    {
        _setting = _settingManager.Get();

        IpAddress = _setting.IpAddress;
        Port = _setting.Port.ToString();
        UserName = _setting.UserName;
        Password = _setting.PassWord;
        IsSavePassword = _setting.IsSavePassword;
    }

    public void ConfirmNavigationRequest(NavigationContext navigationContext, Action<bool> continuationCallback)
    {
        continuationCallback(SaveSetting());
    }

    #endregion Public Methods

    #region Help Methods

    private async void TestConnectAsync()
    {
        if (!SaveSetting()) return;

        LoadingVisibility = Visibility.Visible;
        var response = await _tcpClientService.TestConnectAsync();
        LoadingVisibility = Visibility.Collapsed;

        if (response.IsSuccess)
        {
            _dialogService.ShowMessageDialog(response.Data);
        }
        else
        {
            _dialogService.ShowMessageDialog(response.ErrorMessage, response.Data);
        }
    }

    private void ChangePassword()
    {
        var param = new DialogParameters()
            {
                {nameof(Setting.UserName), _setting.UserName }
            };
        _dialogService.ShowDialog(nameof(ChangePasswordDialog), param, arg =>
        {
            if (arg.Result == ButtonResult.Yes)
            {
                var response = arg.Parameters.GetValue<TcpResponse>("ResponseMessage");

                if (response.IsSuccess)
                {
                    _dialogService.ShowMessageDialog(response.Data);
                    ClearPassword();
                }
                else
                {
                    _dialogService.ShowMessageDialog(response.ErrorMessage, response.Data);
                }
            }
        });
    }

    private void ClearPassword()
    {
        Password = string.Empty;
        IsSavePassword = false;
        SaveSetting();
    }

    private bool SaveSetting()
    {
        try
        {
            _setting = _settingManager.Create(IpAddress, Port, UserName, Password, IsSavePassword);
            _settingManager.Save(_setting);
            return true;
        }
        catch (ArgumentException ex)
        {
            _dialogService.ShowMessageDialog(ex.Message, "系统设置参数错误");
            return false;
        }
    }

    private void Test()
    {
        _dialogService.ShowConfirmDialog("Hello Message", "My Title", arg =>
        {
            if (arg.Result == ButtonResult.OK)
                MessageBox.Show("Yes");
        });
    }

    #endregion Help Methods
}