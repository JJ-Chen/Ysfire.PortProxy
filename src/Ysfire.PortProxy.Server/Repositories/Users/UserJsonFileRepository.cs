using System.Collections.Generic;
using System.Linq;
using Ysfire.PortProxy.Domains.Users;
using Ysfire.PortProxy.Shared;
using Utilities = Ysfire.PortProxy;

namespace Ysfire.PortProxy.Repositories.Users;

public class UserJsonFileRepository : BaseJsonFileRepository<User>, IUserRepository
{
    public UserJsonFileRepository() : base(nameof(User))
    {
    }

    public User Get(string userName)
    {
        return Instance.FirstOrDefault(user => user.Name == userName);
    }

    protected override void Watcher_OnChanged(FileWatcher<List<User>> monitor)
    {
        // 初始化仓储，添加种子数据
        if (monitor.Current == null || monitor.Current.Count == 0)
        {
            Add(new User("ysfire", "123"));
            return;
        }

        var userList = new List<User>(monitor.Current);

        // 存在未更新的密码
        if (userList.Exists(user => !string.IsNullOrWhiteSpace(user.Password)))
        {
            // 更新密码
            foreach (var user in userList.Where(user => !string.IsNullOrWhiteSpace(user.Password)))
            {
                user.SetToken();
            }

            Save(userList);
        }
    }
}