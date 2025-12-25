using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test.Retirement.Common.GetUserinfo
{
    public interface IUserInfo
    {
        /// <summary>
        /// 主键
        /// </summary>
        long Id { get; }

        /// <summary>
        /// 用户名
        /// </summary>
        string Name { get; }
        /// <summary>
        /// 角色ID
        /// </summary>
        long[] RoleID { get; }
        string UserMobilePhone { get; }
    }
}
