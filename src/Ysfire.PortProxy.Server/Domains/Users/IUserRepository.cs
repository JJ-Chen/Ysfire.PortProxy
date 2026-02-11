using Ysfire.PortProxy.Repositories;

namespace Ysfire.PortProxy.Domains.Users;

public interface IUserRepository : IBaseRepository<User>
{
    public User Get(string userName);
}