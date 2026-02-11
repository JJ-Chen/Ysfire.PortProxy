using System;
using System.Collections.Generic;
using System.Text;

namespace Ysfire.PortProxy.Shared;

public static class Text
{
    /// <summary>
    /// 尝试检测字节数据的编码格式
    /// </summary>
    public static Encoding TryEncoding(List<byte> data)
    {
        if (data == null || data.Count == 0)
            return Encoding.UTF8;

        byte[] buffer = data.ToArray();
        return TryEncoding(buffer);
    }

    /// <summary>
    /// 尝试检测字节数据的编码格式
    /// </summary>
    public static Encoding TryEncoding(byte[] data)
    {
        if (data == null || data.Length == 0)
            return Encoding.UTF8;

        // 检测 BOM
        if (data.Length >= 3 && data[0] == 0xEF && data[1] == 0xBB && data[2] == 0xBF)
            return Encoding.UTF8;

        if (data.Length >= 2 && data[0] == 0xFF && data[1] == 0xFE)
            return Encoding.Unicode;

        if (data.Length >= 2 && data[0] == 0xFE && data[1] == 0xFF)
            return Encoding.BigEndianUnicode;

        // 尝试作为 UTF-8 解码
        try
        {
            var decoder = Encoding.UTF8.GetDecoder();
            decoder.GetCharCount(data, 0, data.Length, false);
            return Encoding.UTF8;
        }
        catch
        {
            // UTF-8 解码失败，尝试其他编码
        }

        // 默认返回 UTF-8
        return Encoding.UTF8;
    }
}