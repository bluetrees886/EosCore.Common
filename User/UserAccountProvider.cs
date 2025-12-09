using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.User
{
    public class UserAccountProvider : IUserAccountProvider
    {
        private object _listObject = new object();
        private System.Collections.Concurrent.ConcurrentBag<IUserAccountProvider> _list = new System.Collections.Concurrent.ConcurrentBag<IUserAccountProvider>();
        public static UserAccountProvider Instance
        {
            get;
        } = new UserAccountProvider();

        public UserAccount? CurrentUser
        {
            get
            {
                UserAccount? userAccount;
                foreach (var item in _list)
                {
                    if ((userAccount = item.CurrentUser) != null)
                        return userAccount;
                }
                return default;
            }
        }

        public void Add(IUserAccountProvider userAccountProvider)
        {
            if (userAccountProvider == null)
                throw new ArgumentNullException(nameof(userAccountProvider));
            lock (_listObject)
            {
                if (!_list.Any(provider => provider == userAccountProvider))
                    _list.Add(userAccountProvider);
            }
        }

        public bool CheckLogin(bool redirect = true, string redirectPath = "/login")
        {
            foreach (var item in _list)
            {
                if (item.CheckLogin(redirect, redirectPath))
                    return true;
            }
            return false;
        }

        private UserAccountProvider()
        {

        }
    }
}
