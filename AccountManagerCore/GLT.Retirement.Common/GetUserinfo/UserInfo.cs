using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using Test.Retirement.Common.CfgHelper;

namespace Test.Retirement.Common.GetUserinfo
{
    public class UserInfo : IUserInfo
    {
        private readonly IHttpContextAccessor _accessor;

        public UserInfo(IHttpContextAccessor accessor)
        {
            _accessor = accessor;
        }

        /// <summary>
        /// 用户Id
        /// </summary>
        public virtual long Id
        {
            get
            {
                var id = _accessor?.HttpContext?.User?.FindFirst(ClaimTypes.Sid);
                if (id != null && id.Value.NotNull())
                {
                    return id.Value.ToLong();
                }
                return 0;
            }
        }

        /// <summary>
        /// 用户名
        /// </summary>
        public string Name
        {
            get
            {
                var name = _accessor?.HttpContext?.User?.FindFirst(ClaimTypes.Name);

                if (name != null && name.Value.NotNull())
                {
                    return name.Value;
                }

                return "";
            }
        }

        /// <summary>
        /// 权限ID数组
        /// </summary>
        public long[] RoleID
        {
            get
            {
                var Role = _accessor?.HttpContext?.User?.FindFirst(ClaimTypes.Role);

                if (Role != null && Role.Value.NotNull())
                {
                    return Role.Value.Split(',').Select(long.Parse).ToArray(); //Role.Value.ToLong();
                }

                return new long[] { };
            }
        }

        /// <summary>
        /// 用户名
        /// </summary>
        public string UserMobilePhone
        {
            get
            {
                var MobilePhone = _accessor?.HttpContext?.User?.FindFirst(ClaimTypes.MobilePhone);

                if (MobilePhone != null && MobilePhone.Value.NotNull())
                {
                    return MobilePhone.Value;
                }

                return "";
            }
        }
    }
}