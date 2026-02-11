namespace Ysfire.PortProxy.DTO.Users;

public class ChangePasswordDto
{
    public string UserName { get; set; }
    public string OldPassword { get; set; }
    public string NewPassword { get; set; }
}