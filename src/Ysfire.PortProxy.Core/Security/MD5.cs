using System.Text;

namespace Ysfire.PortProxy.Security;

public class MD5
{
    /// <summary>
    /// MD5 加密
    /// </summary>
    /// <param name="str"></param>
    /// <returns></returns>
    public static string ComputeHash(string str)
    {
        var stringBuilder = new StringBuilder();

        using (var md5 = System.Security.Cryptography.MD5.Create())
        {
            // 将输入字符串转换为字节数组并计算哈希。
            byte[] data = md5.ComputeHash(Encoding.UTF8.GetBytes(str));

            /// X为 十六进制 X都是大写 x都为小写
            /// 2为 每次都是两位数
            /// 假设有两个数10和26，正常情况十六进制显示0xA、0x1A，这样看起来不整齐，为了好看，可以指定"X2"，这样显示出来就是：0x0A、0x1A。
            /// 遍历哈希数据的每个字节
            /// 并将每个字符串格式化为十六进制字符串。
            int length = data.Length;

            for (int i = 0; i < length; i++)
                stringBuilder.Append(data[i].ToString("x2"));
        }

        return stringBuilder.ToString();
    }

    /// <summary>
    /// 校验 MD5
    /// </summary>
    /// <param name="str"></param>
    /// <param name="hash"></param>
    /// <returns></returns>
    public static bool VerifyHash(string str, string hash)
    {
        string hashOfInput = ComputeHash(str);
        return hashOfInput.CompareTo(hash) == 0;
    }
}