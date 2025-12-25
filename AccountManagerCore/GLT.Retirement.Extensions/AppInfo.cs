using Autofac;
using Test.Retirement.Model.SysModels;
using Test.Retirement.Model.SysModels.Main;
using Test.Retirement.Model.TableEntity.Main;

namespace Test.Retirement.Extensions
{
    /// <summary>
    /// 系统全局变量
    /// </summary>
    public class AppInfo
    {
        public static IContainer Container { get; set; }

        /// <summary>
        /// 登录系统的用户信息
        /// </summary>
        public static UserModel User { get; set; }

        public static AutoUpdateInfo autoUpdate { get; set; }

        /// <summary>
        /// 传递参数内容
        /// </summary>
        public static FormModel formModel { get; set; }

        public static long MacID { get; set; }

        /// <summary>
        /// 当前机器版本
        /// </summary>
        public static string MachineVersion { get; set; }

        public static string MachineName { get; set; }

        /// <summary>
        /// 机器型号
        /// </summary>
        public static string SeriesNo { get; set; }

        /// <summary>
        /// 是否可以继续下去
        /// </summary>
        public static bool IsCan { get; set; }

        public static List<MachineCommandModel> machineCommandModels { get; set; }
        public static List<CommandsModel> commandsModels { get; set; }
        public static List<SysConfig> sysConfigs { get; set; }

        public static void ClearAll()
        {
            MacID = 0; // 对于值类型，重置为默认值
            MachineVersion = null;
            SeriesNo = null;
            IsCan = false; // 重置为默认布尔值或业务上的初始状态

            // 列表可以清空元素或直接置为null，根据需求选择
            if (machineCommandModels != null)
                machineCommandModels.Clear();
            else
                machineCommandModels = new List<MachineCommandModel>();

            if (commandsModels != null)
                commandsModels.Clear();
            else
                commandsModels = new List<CommandsModel>();
        }
    }

    public class AutoUpdateInfo
    {
        /// <summary>
        /// 当前版本
        /// </summary>
        public string currentVersion
        {
            get; set;
        }

        /// <summary>
        /// 当前程序主目录
        /// </summary>
        public string currentExePath
        {
            get; set;
        }
    }
}