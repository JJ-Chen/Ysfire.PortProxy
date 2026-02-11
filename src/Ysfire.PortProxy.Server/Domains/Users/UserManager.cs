namespace Ysfire.PortProxy.Domains.Users;

public class UserManager(IUserRepository repository)
{
    internal bool ChangePassword(string userName, string oldEncryptedPassword, string newEncryptedPassword)
    {
        var user = repository.Get(userName);
        if (user == null) return false;

        if (user.ValidPassword(oldEncryptedPassword))
        {
            user.ChangePassword(newEncryptedPassword);
            repository.Update();
            return true;
        }
        else
        {
            return false;
        }
    }

    public bool ValidPassword(string userName, string encryptedPassword)
    {
        var user = repository.Get(userName);
        return user?.ValidPassword(encryptedPassword) ?? false;
    }
}