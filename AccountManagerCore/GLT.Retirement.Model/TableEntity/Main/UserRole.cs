using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test.Retirement.Model.TableEntity.Main
{
    /// <summary>
    /// 用户角色表
    /// </summary>
    [Serializable]
    [SugarTable("Sys_UserRole")]
    public class UserRole
    {


        /// <summary>
        /// 用户ID
        /// </summary>
        [SugarColumn(IsPrimaryKey = true)]
        public long UserID { get; set; }

        /// <summary>
        /// 角色ID
        /// </summary>
        [SugarColumn(IsPrimaryKey = true)]
        public long RoleID { get; set; }
    }

}