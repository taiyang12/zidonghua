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
using Test.Retirement.Model.SysModels.Main;

namespace Test.Retirement.IServices.AccountManager.SysManager
{
    public interface ITestPlanServices : IBasicServices
    {
        /// <summary>
        /// 获取列表树
        /// </summary>
        /// <param name="testPlanSearch"> </param>
        /// <returns> </returns>
        Task<UIDataGrid> GetPlanData(TestPlanSearch testPlanSearch);

        /// <summary>
        /// 获取测试计划命令
        /// </summary>
        /// <param name="testPlanSearch"> </param>
        /// <returns> </returns>
        Task<UIDataGrid> GetCommaData(TestPlanSearch testPlanSearch);

        /// <summary>
        /// 保存计划
        /// </summary>
        /// <param name="activePlan"> </param>
        /// <returns> </returns>
        Task<MessageResult> SavePlan(ActivePlan activePlan);

        /// <summary>
        /// 修改计划
        /// </summary>
        /// <param name="activePlan"> </param>
        /// <returns> </returns>
        Task<MessageResult> EditPlan(ActivePlan activePlan);

        /// <summary>
        /// 分配角色到用户
        /// </summary>
        /// <param name="Plan"> </param>
        /// <param name="UserID"> </param>
        /// <returns> </returns>
        Task<MessageResult> AllotPlanUser(long Plan, long[] UserID);

        /// <summary>
        /// 获取计划详情
        /// </summary>
        /// <param name="PlanID"> </param>
        /// <returns> </returns>
        Task<RulePlanModel> GetPlan(long PlanID);

        /// <summary>
        /// </summary>
        /// <returns> </returns>
        Task<List<RulePlanModel>> GetPlanList(long UserID);

        /// <summary>
        /// 主机ID获取版本
        /// </summary>
        /// <param name="MacID"> </param>
        /// <returns> </returns>
        Task<MachineCommandModel> GetMachineVersion(long MacID);

        /// <summary>
        /// 导出word
        /// </summary>
        /// <param name="WorkNo"> </param>
        /// <param name="SNCode"> </param>
        /// <returns> </returns>
        Task<PlanWord> GetPlanWord(string WorkNo, string SNCode);

        /// <summary>
        /// 打印
        /// </summary>
        /// <param name="WorkNo"> </param>
        /// <returns> </returns>
        Task<PlanWord> GetPrintInfo(string WorkNo);
    }
}