using Ysfire.PortProxy.Security;

namespace Ysfire.PortProxy.Domains.Users;

public class User
{
    #region Constructors

    public User(string name, string password, string salt = "")
    {
        Name = name;
        Password = password;
        Salt = salt;
        SetToken();
    }

    public User()
    {
    }

    #endregion Constructors

    #region Properties

    /// <summary>
    /// 用户名
    /// </summary>
    public string Name { get; set; }

    /// <summary>
    /// 明文密码，仅用于服务器后台
    /// </summary>
    public string Password { get; set; }

    /// <summary>
    /// 加密密码，用于实际校验
    /// </summary>
    public string Token { get; set; }

    /// <summary>
    /// 加密用的盐
    /// </summary>
    public string Salt { get; set; }

    #endregion Properties

    #region Public Methods

    /// <summary>
    /// 校验密码
    /// </summary>
    /// <param name="password"></param>
    /// <returns></returns>
    public bool ValidPassword(string encryptedPassword)
    {
        return ComputeTokenByEncryptedPassword(encryptedPassword) == Token;
    }

    public User ChangePassword(string encryptedPassword)
    {
        Token = ComputeTokenByEncryptedPassword(encryptedPassword);
        return this;
    }

    public void SetToken()
    {
        Token = ComputeToken(Password);
        Password = string.Empty;
    }

    #endregion Public Methods

    #region Help Methods

    /// <summary>
    /// 通过原始密码生成 token
    /// </summary>
    /// <param name="password"></param>
    /// <returns></returns>
    private string ComputeToken(string password)
    {
        return MD5.ComputeHash(MD5.ComputeHash(Name + password) + Salt);
    }

    /// <summary>
    /// 通过加密密码生成 token
    /// </summary>
    /// <param name="encryptedPassword"></param>
    /// <returns></returns>
    private string ComputeTokenByEncryptedPassword(string encryptedPassword)
    {
        return MD5.ComputeHash(encryptedPassword + Salt);
    }

    #endregion Help Methods
}