using System;
using System.IO;

namespace Ysfire.PortProxy.Shared;

public class Util
{
    /// <summary>
    /// 应用程序基础目录
    /// </summary>
    public static string ApplicationDirectory
    {
        get
        {
            if (string.IsNullOrEmpty(field))
                ApplicationDirectory = AppDomain.CurrentDomain.BaseDirectory;
            return field;
        }
        set
        {
            if (value != null && value.EndsWith("\\"))
                value = value.Remove(value.Length - 1, 1);
            field = value;
        }
    }

    /// <summary>
    /// 如果类型是基本类型、值类型、枚举或 TimeSpan
    /// </summary>
    public static bool IsBasicType(Type type)
    {
        if (typeof(IConvertible).Equals(type.GetInterface(typeof(IConvertible).FullName))) return true;
        if (type.IsEnum) return true;
        return type.Name.ToLower() switch
        {
            "timespan" => true,
            _ => false,
        };
    }

    /// <summary>
    /// 将输入的值转换为指定的类型并返回
    /// </summary>
    public static T To<T>(object value)
    {
        try
        {
            if (value == null) return default;
            Type type = typeof(T);
            //对于不能顺利转换的,采用Parse方法进行构造
            switch (type.Name.ToLower())
            {
                case "timespan":
                    {
                        if (type.Equals(typeof(int)) || type.Equals(typeof(long)))
                        {
                            return (T)(object)new TimeSpan((long)value);
                        }
                        return (T)(object)TimeSpan.Parse(value.ToString());
                    }
                case "datetime":
                    {
                        if (type.Equals(typeof(int)) || type.Equals(typeof(long)))
                        {
                            return (T)(object)new DateTime((long)value);
                        }
                        return (T)(object)DateTime.Parse(value.ToString());
                    }
            }
            if (type.IsEnum) return (T)Enum.Parse(type, value.ToString());

            if (typeof(IConvertible).Equals(type.GetInterface(typeof(IConvertible).FullName)))
                return (T)Convert.ChangeType(value, typeof(T));
            return (T)value;
        }
        catch
        {
            return default(T);
        }
    }

    /// <summary>
    /// 将指定值转换为指定类型
    /// </summary>
    public static object To(object value, Type type)
    {
        try
        {
            if (type == typeof(object)) return value;
            if (type.IsInstanceOfType(value)) return value;
            return Convert.ChangeType(value, type);
        }
        catch { return null; }
    }

    /// <summary>
    /// 处理路径，支持创建不存在的文件/文件夹
    /// </summary>
    public static string PathOf(string path, bool createOnNotExists = false, bool isFile = true, bool underApplicationDirectory = false)
    {
        if (string.IsNullOrEmpty(path)) return null;
        path = path.Replace('\\', Path.DirectorySeparatorChar).Replace('/', Path.DirectorySeparatorChar);
        if (underApplicationDirectory)
        {
            if (!path.ToLower().StartsWith(ApplicationDirectory.ToLower()))
            {
                if (path[0] == Path.DirectorySeparatorChar)
                    path = ApplicationDirectory + path;
                else
                    path = ApplicationDirectory + Path.DirectorySeparatorChar + path;
            }
        }

        if (createOnNotExists)
        {
            DirectoryInfo di = null;
            FileInfo fi = null;
            if (isFile)
            {
                fi = new FileInfo(path);
                if (fi.Exists) return path;
                di = fi.Directory;
            }
            else
            {
                di = new DirectoryInfo(path);
                if (di.Exists) return path;
            }
            if (di != null) di.Create();
            if (fi != null)
            {
                using var fs = fi.Create();
            }
        }
        return path;
    }
}