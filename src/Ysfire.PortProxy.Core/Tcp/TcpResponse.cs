namespace Ysfire.PortProxy.Tcp;

public class TcpResponse
{
    public TcpResponse()
    {
    }

    public TcpResponse(bool isSuccess, string data, string errorMessage)
    {
        IsSuccess = isSuccess;
        Data = data;
        ErrorMessage = errorMessage;
    }

    public bool IsSuccess { get; set; }
    public string Data { get; set; }
    public string ErrorMessage { get; set; }
}