using System.Text.RegularExpressions;

namespace Ysfire.PortProxy.Shared;

public static partial class StringExtentions
{
    public static bool IsIPAddress(this string str)
    {
        if (string.IsNullOrWhiteSpace(str)) return false;
        return IPAddressRegex().IsMatch(str);
    }

    public static bool IsPort(this string str)
    {
        if (string.IsNullOrWhiteSpace(str)) return false;
        return PortRegex().IsMatch(str);
    }

    [GeneratedRegex(@"^(?:(?:25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)\.){3}(?:25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)$")]
    private static partial Regex IPAddressRegex();

    [GeneratedRegex(@"^([0-9]|[1-9]\d|[1-9]\d{2}|[1-9]\d{3}|[1-5]\d{4}|6[0-4]\d{3}|65[0-4]\d{2}|655[0-2]\d|6553[0-5])$")]
    private static partial Regex PortRegex();
}