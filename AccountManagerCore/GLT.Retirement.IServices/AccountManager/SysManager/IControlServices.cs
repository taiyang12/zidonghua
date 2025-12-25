using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Retirement.IServices.Basic;
using Test.Retirement.Model.ControlModel;
using Test.Retirement.Model.SearchModel;

namespace Test.Retirement.IServices.AccountManager.SysManager
{
    public interface IControlServices : IBasicServices
    {
        Task<UIDataGrid> GetUser(UserSearch userSearch);

        /// <summary>
        /// 获取其他机器的命令
        /// </summary>
        /// <param name="userSearch"> </param>
        /// <returns> </returns>
        Task<UIDataGrid> GetOtherCmd(CommandsSearch userSearch);
    }
}