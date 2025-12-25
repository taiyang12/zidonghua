using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test.Retirement.Model.TableEntity.Main
{
    [SugarTable("Sys_RoleMenuBtn")]
    public class RoleMenuBtn
    {
        [SugarColumn(IsPrimaryKey = true)]
        public long RoleID { get; set; }
        [SugarColumn(IsPrimaryKey = true)]
        public long MenuID { get; set; }
        [SugarColumn(IsPrimaryKey = true)]
        public long BtnID { get; set; }
    }
}
