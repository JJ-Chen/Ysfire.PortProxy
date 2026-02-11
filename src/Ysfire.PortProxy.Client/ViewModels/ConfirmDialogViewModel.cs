namespace Ysfire.PortProxy.ViewModels;

public class ConfirmDialogViewModel : BindableBase, IDialogAware
{
    #region Constructors

    public ConfirmDialogViewModel()
    {
        OKCommand = new DelegateCommand(OK);
        CancelCommand = new DelegateCommand(Cancel);
    }

    #endregion Constructors

    public DialogCloseListener RequestClose { get; }

    #region Properties

    private string _title = "确认提示";

    public string Title
    {
        get { return _title; }
        set { SetProperty(ref _title, value); }
    }

    private string _message = string.Empty;

    public string Message
    {
        get { return _message; }
        set { SetProperty(ref _message, value); }
    }

    public DelegateCommand OKCommand { get; private set; }

    public DelegateCommand CancelCommand { get; private set; }

    #endregion Properties

    #region Public Methods

    public bool CanCloseDialog() => true;

    public void OnDialogClosed()
    {
    }

    public void OnDialogOpened(IDialogParameters parameters)
    {
        Title = parameters.GetValue<string>(nameof(Title));
        Message = parameters.GetValue<string>(nameof(Message));
    }

    #endregion Public Methods

    #region Help Methods

    private void OK()
    {
        RequestClose.Invoke(new DialogResult(ButtonResult.OK));
    }

    private void Cancel()
    {
        RequestClose.Invoke(new DialogResult(ButtonResult.Cancel));
    }

    #endregion Help Methods
}