using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test.Retirement.Model.SysEnum
{
    /// <summary>
    /// 缓存枚举
    /// </summary>
    public enum CacheTypeEnum
    {
        /// <summary>
        /// 系统模块菜单进行缓存
        /// </summary>
        _MenuCache = 1,

        /// <summary>
        /// 系统管理--菜单管理--系统缓存
        /// </summary>
        _MenuListCache = 2,

        /// <summary>
        /// 角色按钮进行缓存
        /// </summary>
        _ButtonAuthCache = 3,

        /// <summary>
        /// 权限认证的时候的缓存
        /// </summary>
        _MenuAuthCache = 4,

        /// <summary>
        /// 功能角色按钮进行缓存
        /// </summary>
        _FunButtonAuthCache = 5,

        /// <summary>
        /// 功能权限认证的时候的缓存
        /// </summary>
        _FunMenuAuthCache = 6,

        /// <summary>
        /// 功能系统模块菜单进行缓存
        /// </summary>
        _FunMenuCache = 7,

        /// <summary>
        /// 数据库链接字符串
        /// </summary>
        _DbConnectionCahce = 8,

        /// <summary>
        /// 当前登陆人缓存
        /// </summary>
        _CurrentUserInfo = 9,

        /// <summary>
        /// 获取Saas平台的角色菜单权限
        /// </summary>
        _SaasMenuAuthCache = 10,

        /// <summary>
        /// 获取Saas平台的角色按钮权限
        /// </summary>
        _SaasBUttonAuthCache = 11,
    }
}