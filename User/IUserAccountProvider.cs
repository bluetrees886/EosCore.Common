using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EosCore.Common.User
{
    public interface IUserAccountProvider
    {
        UserAccount? CurrentUser
        {
            get;
        }
        bool CheckLogin(bool redirect = true, string redirectPath = "/login");
    }
}
