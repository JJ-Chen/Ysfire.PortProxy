using System;

namespace Ysfire.PortProxy.Shared;

/// <summary>
/// Unix 时间戳转换工具类
/// </summary>
public class UnixTime
{
    /// <summary>
    /// 将 DateTime 转换为 Unix 时间戳（秒）
    /// </summary>
    public static long Seconds(DateTime time)
    {
        return (time.ToUniversalTime().Ticks - 621355968000000000) / 10000000;
    }

    /// <summary>
    /// 将 DateTime 转换为 Unix 时间戳（毫秒）
    /// </summary>
    public static long Milliseconds(DateTime time)
    {
        return (time.ToUniversalTime().Ticks - 621355968000000000) / 10000;
    }

    /// <summary>
    /// 将 Unix 时间戳（秒）转换为 DateTime
    /// </summary>
    public static DateTime SecondsToDateTime(long seconds)
    {
        return ToDateTime((double)seconds * 1000);
    }

    /// <summary>
    /// 将 Unix 时间戳（毫秒）转换为 DateTime
    /// </summary>
    public static DateTime ToDateTime(long ms)
    {
        return ToDateTime((double)ms);
    }

    /// <summary>
    /// 将 Unix 时间戳（毫秒，浮点）转换为 DateTime
    /// </summary>
    public static DateTime ToDateTime(double ms)
    {
        System.DateTime time = DateTime.MinValue;
        System.DateTime startTime = TimeZoneInfo.ConvertTimeFromUtc(new System.DateTime(1970, 1, 1), TimeZoneInfo.Local);
        time = startTime.AddMilliseconds(ms);
        return time;
    }
}