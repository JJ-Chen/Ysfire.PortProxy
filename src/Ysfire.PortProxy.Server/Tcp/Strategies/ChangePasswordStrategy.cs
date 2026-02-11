using System.Text.Json;
using Ysfire.PortProxy.Domains.Users;
using Ysfire.PortProxy.DTO.Users;

namespace Ysfire.PortProxy.Tcp.Strategies;

public class ChangePasswordStrategy(UserManager userManager) : ITcpStrategy
{
    public TcpResponse Execute(string jsonPram)
    {
        var dto = JsonSerializer.Deserialize<ChangePasswordDto>(jsonPram);
        bool result = userManager.ChangePassword(dto.UserName, dto.OldPassword, dto.NewPassword);

        return result
            ? new TcpResponse(true, "修改成功", string.Empty)
            : new TcpResponse(false, "修改失败", "用户名或原密码不正确，请修改后重试。");
    }
}