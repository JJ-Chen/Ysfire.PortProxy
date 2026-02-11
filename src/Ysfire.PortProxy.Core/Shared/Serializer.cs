using System;
using System.Text.Json;
using System.Xml.Serialization;

namespace Ysfire.PortProxy.Shared;

public static class Serializer
{
    private static readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        WriteIndented = true
    };

    /// <summary>
    /// 将对象序列化为 JSON 字符串
    /// </summary>
    public static string JsonSerialize(object obj)
    {
        if (obj == null) return "";
        try
        {
            return JsonSerializer.Serialize(obj, _jsonOptions);
        }
        catch
        {
            throw;
        }
    }

    /// <summary>
    /// 将 JSON 字符串反序列化为指定类型的对象
    /// </summary>
    public static object JsonDeserialize(Type type, string json)
    {
        if (string.IsNullOrEmpty(json)) return null;
        try
        {
            return JsonSerializer.Deserialize(json, type, _jsonOptions);
        }
        catch
        {
            throw;
        }
    }

    /// <summary>
    /// 将对象序列化为 XML 字符串
    /// </summary>
    public static string XmlSerialize(object obj)
    {
        if (obj == null) return "";
        try
        {
            var serializer = new XmlSerializer(obj.GetType());
            using (var writer = new System.IO.StringWriter())
            {
                serializer.Serialize(writer, obj);
                return writer.ToString();
            }
        }
        catch
        {
            throw;
        }
    }

    /// <summary>
    /// 将 XML 字符串反序列化为指定类型的对象
    /// </summary>
    public static object XmlDeSerialize(Type type, string xml)
    {
        if (string.IsNullOrEmpty(xml)) return null;
        try
        {
            var serializer = new XmlSerializer(type);
            using (var reader = new System.IO.StringReader(xml))
            {
                return serializer.Deserialize(reader);
            }
        }
        catch
        {
            throw;
        }
    }

    /// <summary>
    /// 将对象序列化为二进制数据
    /// </summary>
    public static byte[] BinarySerializeB(object obj)
    {
        if (obj == null) return new byte[] { 0 };
        try
        {
            var json = JsonSerialize(obj);
            return System.Text.Encoding.UTF8.GetBytes(json);
        }
        catch
        {
            throw;
        }
    }

    /// <summary>
    /// 将二进制数据反序列化为指定类型的对象
    /// </summary>
    public static object BinaryDeSerializeB(Type type, byte[] data)
    {
        if (data == null || data.Length == 0) return null;
        try
        {
            var json = System.Text.Encoding.UTF8.GetString(data);
            return JsonDeserialize(type, json);
        }
        catch
        {
            throw;
        }
    }
}