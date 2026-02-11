using System.Diagnostics;

namespace Ysfire.PortProxy.ExternalCommand;

public class CMD
{
    public static void Execute(string cmd)
    {
        Execute(cmd, out string output, out string error);
    }

    public static void Execute(string cmd, out string output, out string error)
    {
        // 参数 /C，表示执行字符串指定的命令然后终止
        var processStartInfo = new ProcessStartInfo("cmd", $"/C {cmd}")
        {
            CreateNoWindow = true,
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true
        };

        using var process = new Process
        {
            StartInfo = processStartInfo
        };
        process.Start();

        output = process.StandardOutput.ReadToEnd();
        error = process.StandardError.ReadToEnd();

        process.WaitForExit();
        process.Close();
    }

    public static void Execute(string fileName, string arguments)
    {
        var processStartInfo = new ProcessStartInfo(fileName, arguments);
        using var process = new Process
        {
            StartInfo = processStartInfo
        };
        process.Start();
    }
}