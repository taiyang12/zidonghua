using JC.Manager.Model.SysModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Retirement.IServices.Basic;
using Test.Retirement.Model.ControlModel;
using Test.Retirement.Model.SearchModel;
using Test.Retirement.Model.SysModels;

namespace Test.Retirement.IServices.AccountManager.SysManager
{
    public interface IOtherCommandServices : IBasicServices
    {
        /// <summary>
        /// 获取其他命令
        /// </summary>
        /// <param name="commandsSearch"> </param>
        /// <returns> </returns>
        Task<UIDataGrid> GetOtherCmd(long Machine);

        /// <summary>
        /// 其他机型
        /// </summary>
        /// <param name="machineSearch"> </param>
        /// <returns> </returns>
        Task<UIDataGrid> GetMachineData(MachineSearch machineSearch);

        Task<MessageResult> SaveCmd(ActivePlan activePlan);

        Task<MessageResult> UpdateCmd(ActivePlan activePlan);

        Task<ActivePlan> GetOtherCmds(long PlanID);
    }
}