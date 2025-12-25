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
using Test.Retirement.Model.TableEntity.Main;

namespace Test.Retirement.IServices.AccountManager.SysManager
{
    public interface ICommandServices : IBasicServices
    {
        #region 机器

        Task<UIDataGrid> GetMachineData(MachineSearch machineSearch);

        #endregion 机器

        #region 命令

        /// <summary>
        /// 型号
        /// </summary>
        /// <param name="MachineID"> </param>
        /// <returns> </returns>
        Task<UIDataGrid> GetSeriesData(long MachineID);

        /// <summary>
        /// 命令
        /// </summary>
        /// <param name="MachineID"> </param>
        /// <returns> </returns>
        Task<UIDataGrid> GetCommandData(CommandsSearch commandsSearch);

        /// <summary>
        /// 根据Code获取树形数据
        /// </summary>
        /// <param name="Code"> </param>
        /// <returns> </returns>
        Task<List<TreeGridModel>> GetTreeData();
        Task<List<SelectViewData>> GetCopyData();
        #endregion 命令

        #region 分配

        Task<bool> AllotFunMenuButton(List<DTreeResult> dTreeResults, long RoleID);

        Task<List<TreeGridModel>> GetCommandsData();

        Task<List<string>> GetRoleModelData(string ID);

        Task<List<MachineCommandModel>> MachineCommandModels(string Code, long RoleID);

        #endregion 分配

        #region 参数

        Task<List<SysConfig>> GetSysConfigs();

        #endregion 参数

        #region 复制
       Task<bool> CopyCommand(CopyItem copyItem);
        #endregion
    }
}