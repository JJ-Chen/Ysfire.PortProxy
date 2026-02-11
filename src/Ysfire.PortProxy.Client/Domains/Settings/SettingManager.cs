using Ysfire.PortProxy.Shared;
using static Ysfire.PortProxy.Shared.FileWatcher;

namespace Ysfire.PortProxy.Domains.Settings;

public class SettingManager
{
    private static readonly string _path = Util.PathOf("Setting.json", true, true, true);
    private static FileWatcher<Setting> _fileWatcher = new(_path, SourceType.Json);
    private static Setting _instance;

    public SettingManager()
    {
        _fileWatcher.Trigger();
        _instance = _fileWatcher.Current ?? new Setting();
    }

    public Setting Get() => _instance;

    public Setting Create(string ipAddress, string port, string userName, string passwrod, bool isSavePassword = false)
    {
        return new Setting(ipAddress, port, userName, passwrod, isSavePassword);
    }

    public void Save(Setting setting)
    {
        _instance = setting;

        var saveSetting = new Setting()
        {
            IpAddress = setting.IpAddress,
            Port = setting.Port,
            UserName = setting.UserName,
            PassWord = setting.IsSavePassword ? setting.PassWord : string.Empty,
            IsSavePassword = setting.IsSavePassword
        };
        _fileWatcher.Save(saveSetting);
    }
}