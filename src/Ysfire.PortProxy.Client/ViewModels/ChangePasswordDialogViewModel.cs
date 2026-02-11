using System.Windows;
using Ysfire.PortProxy.Domains.Settings;
using Ysfire.PortProxy.DTO.Users;
using Ysfire.PortProxy.Security;
using Ysfire.PortProxy.Tcp;

namespace Ysfire.PortProxy.ViewModels;

public class ChangePasswordDialogViewModel : BindableBase, IDialogAware
{
    #region Fields

    private string _userName;

    #endregion Fields

    #region Constructors

    public ChangePasswordDialogViewModel(TcpClientService tcpClientService)
    {
        SubmitCommand = new DelegateCommand(SubmitAsync);
        CancelCommand = new DelegateCommand(Cancel);
        _tcpClientService = tcpClientService;
    }

    #endregion Constructors

    public DialogCloseListener RequestClose { get; }

    #region Properties

    public string Title { get; } = "修改密码";

    private string _oldPassword;

    public string OldPassword
    {
        get { return _oldPassword; }
        set { SetProperty(ref _oldPassword, value); }
    }

    private string _newPassword;
    private readonly TcpClientService _tcpClientService;

    public string NewPassword
    {
        get { return _newPassword; }
        set { SetProperty(ref _newPassword, value); }
    }

    private Visibility _loadingVisibility = Visibility.Collapsed;

    public Visibility LoadingVisibility
    {
        get { return _loadingVisibility; }
        set { SetProperty(ref _loadingVisibility, value); }
    }

    #endregion Properties

    #region Commands

    public DelegateCommand SubmitCommand { get; private set; }
    public DelegateCommand CancelCommand { get; private set; }

    #endregion Commands

    #region Public Methods

    public bool CanCloseDialog() => true;

    public void OnDialogClosed()
    {
    }

    public void OnDialogOpened(IDialogParameters parameters)
    {
        _userName = parameters.GetValue<string>(nameof(Setting.UserName));
    }

    #endregion Public Methods

    #region Help Methods

    private async void SubmitAsync()
    {
        var changePasswordDto = new ChangePasswordDto
        {
            UserName = _userName,
            OldPassword = MD5.ComputeHash(_userName + OldPassword),
            NewPassword = MD5.ComputeHash(_userName + NewPassword)
        };

        LoadingVisibility = Visibility.Visible;
        var response = await _tcpClientService.ChangePasswordAsync(changePasswordDto);
        LoadingVisibility = Visibility.Collapsed;

        var param = new DialogParameters()
            {
                { "ResponseMessage", response }
            };
        RequestClose.Invoke(new DialogResult(ButtonResult.Yes) { Parameters = param });
    }

    private void Cancel()
    {
        RequestClose.Invoke(new DialogResult(ButtonResult.Cancel));
    }

    #endregion Help Methods
}