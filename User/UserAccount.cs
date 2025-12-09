using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Security.Principal;
using System.Dynamic;
using System.Security.Claims;

namespace EosCore.Common.User
{
    public sealed class UserAccount : ClaimsPrincipal, IPrincipal, IIdentity
    {
        public const long SystemUerId = 0L;
        private IIdentity? _identity;
        //private long _userId;
        //private string _userName;
        public dynamic User
        {
            get;
            set;
        }
        public string? OrderCode
        {
            get;
            set;
        }
        public string? Building
        {
            get;
            set;
        }
        public long TenantId
        {
            get;
            set;
        }
        public bool NeedAuthenticated
        {
            get;
            set;
        }
        public override IIdentity Identity
        {
            get
            {
                return this;
            }
        }

        public override bool IsInRole(string role)
        {
            return true;
        }

        public string AuthenticationType
        {
            get
            {
                return _identity?.AuthenticationType ?? string.Empty;
            }
        }

        public bool IsAuthenticated
        {
            get
            {
                //调试环境未设置Form验证情况下_identity会是WindowsIdentify并且是已登录的，因此加判断No
                return _identity != null ? _identity.IsAuthenticated && No > 0 : false;
            }
        }

        public string Name
        {
            get
            {
                return _identity?.Name ?? User.UserCode;
            }
        }

        public long UserId
        {
            get
            {
                return User.UserId;
            }
        }
        public string NickName
        {
            get
            {
                return User.NickName;
            }
        }

        public string TrueName
        {
            get
            {
                return User.TrueName;
            }
        }

        public string UserCode
        {
            get
            {
                return User.UserCode;
            }
        }
        public string? UserName
        {
            get
            {
                string trueName;
                string nickName;
                string userCode;
                return !string.IsNullOrEmpty(trueName = TrueName) ? trueName :
                    (!string.IsNullOrEmpty(nickName = NickName) ? nickName :
                    (string.IsNullOrEmpty(userCode = UserCode) ? _identity?.Name : userCode));
            }
        }
        public long No
        {
            get
            {
                return User.No;
            }
        }

        public string Data
        {
            get;
            private set;
        }

        public UserAccount(IIdentity? identity, dynamic? user, string data = "") : base()
        {
            _identity = identity;
            _add(identity);
            if (user == null)
                User = _emptyUser;
            else
                User = user;
            if (data == null)
                Data = string.Empty;
            else
                Data = data;
        }

        public static UserAccount Empty { get; } = new UserAccount(null);

        private static dynamic _emptyUser;

        static UserAccount()
        {
            _emptyUser = new ExpandoObject();
            _emptyUser.UNID = 0L;
            _emptyUser.UserId = 0L;
            _emptyUser.No = 0L;
            _emptyUser.NickName = string.Empty;
            _emptyUser.TrueName = string.Empty;
            _emptyUser.UserCode = string.Empty;
            _emptyUser.Building = string.Empty;
            _emptyUser.TenantId = 0L;
        }


        private void _add(IIdentity? identity)
        {
            if (identity != null)
            {
                if (identity is ClaimsIdentity ci)
                {
                    AddIdentity(ci);
                }
                else
                {
                    AddIdentity(new ClaimsIdentity(identity));
                }
            }
        }

        public UserAccount(IIdentity? identity) : base()
        {
            _identity = identity;
            _add(identity);
            User = _emptyUser;
            Data = string.Empty;
        }

        public static UserAccount CurrentUser
        {
            get
            {
                return UserAccountProvider.Instance.CurrentUser ?? new UserAccount(null);
            }
        }

        public static bool CheckLogin(bool redirect = true)
        {
            return UserAccountProvider.Instance.CheckLogin(redirect);
        }
    }
}
