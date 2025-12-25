using Autofac;
using Microsoft.AspNetCore.Http;
using Microsoft.VisualBasic.Logging;
using PosStationCommon.HttpEx;
using SqlSugar;
using SqlSugar.Extensions;
using System.Configuration;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Test.Retirement.Common.CfgHelper;
using Test.Retirement.Common.Configuration;
using Test.Retirement.Common.GetUserinfo;
using Test.Retirement.Extensions;
using Test.Retirement.Extensions.AutoFAC;
using Test.Retirement.Extensions.Cache;
using Test.Retirement.Extensions.DI;
using TestPro.Common;
using Yitter.IdGenerator;

namespace TestPro
{
    internal static class Program
    {
        public static Autofac.IContainer Container { get; private set; }

        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        private static void Main()
        {
            Application.ThreadException += new System.Threading.ThreadExceptionEventHandler(Application_ThreadException);

            //获取当前进程
            Process current = Process.GetCurrentProcess();

            //获取所有与当前进程名称相同的进程
            Process[] processArr = Process.GetProcessesByName(current.ProcessName);
            foreach (Process process in processArr)
            {
                //和当前进程路径相同但ID不同
                if (process.MainModule.FileName == current.MainModule.FileName && process.Id != current.Id)
                {
                    //显示已打开的程序窗口，可搜索ShowWindowAsync的更多参数
                    ShowWindowAsync(process.MainWindowHandle, 1);

                    //将窗口放置最前端
                    SetForegroundWindow(process.MainWindowHandle);

                    //退出当前程序/进程
                    return;
                }
            }

            // 创建容器
            var builder = new ContainerBuilder();

            //开始注入ORM 使用SqlSugar
            builder.Register(c =>
            {
                var db = new SqlSugarClient(new ConnectionConfig
                {
                    ConnectionString = ConfigurationManager.AppSettings["MySqlConnetion"].ToString(), //AppSettingsConstVars.DbSqlConnection,
                    DbType = DbType.MySql,
                    IsAutoCloseConnection = true,
                    InitKeyType = InitKeyType.Attribute
                });
                db.Aop.OnLogExecuting = (sql, pars) =>
                {
                    //CWriteLog.Write("SQL执行消息", $"SQL如下：{sql} \r\n参数：{GetParams(pars)}" + "\r\n");
                };
                db.Aop.OnError = (exp) =>
                {
                    //CWriteLog.Write("错误消息", $"SQL错误:{exp.Message}\r\nSQL如下：{exp.Sql}" + "\r\n");
                };
                return db;
            }).As<ISqlSugarClient>().InstancePerLifetimeScope();

            //获取所有窗体类型
            var baseType = typeof(Form);
            builder.RegisterAssemblyTypes(typeof(Program).Assembly)
                .Where(t => baseType.IsAssignableFrom(t) && t != baseType).AsImplementedInterfaces()
                .InstancePerDependency()
                .Named(t => t.Name, typeof(Form));

            builder.RegisterType<UserInfo>().As<IUserInfo>().InstancePerLifetimeScope();
            builder.RegisterType<HttpContextAccessor>().As<IHttpContextAccessor>().InstancePerLifetimeScope();

            //自动注入
            builder.RegisterModule(new AutofacConfig());

            // 构建容器
            Container = builder.Build();
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            AppInfo.Container = Container;
            Application.Run(Container.ResolveNamed<Form>("Login"));

            //注册雪花ID
            var options = new IdGeneratorOptions()
            {
                Method = 1,
                WorkerId = 1,

                WorkerIdBitLength = 6,
                SeqBitLength = 6,
                TopOverCostCount = 2000,

                //MinSeqNumber = 1,
                // MaxSeqNumber = 200,

                // BaseTime = DateTime.Now.AddYears(-10),
            };
            Test.Retirement.Common.CfgHelper.YitIdHelper.SetIdGenerator(options);
            HttpTools.GetInstance();
        }

        private static void Application_ThreadException(object sender, System.Threading.ThreadExceptionEventArgs ex)
        {
            var result = MessageBox.Show($"系统发生错误,您需要退出系统吗？", "异常", MessageBoxButtons.YesNo);
            CWriteLog.Write("错误消息", $"系统发生错误:{ex.Exception.Message}" + "\r\n");
            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private static string GetParams(SugarParameter[] pars)
        {
            return pars.Aggregate("", (current, p) => current + $"{p.ParameterName}:{p.Value}, ");
        }

        [DllImport("User32.dll")]
        private static extern bool ShowWindowAsync(IntPtr hWnd, int cmdShow);

        [DllImport("User32.dll")]
        private static extern bool SetForegroundWindow(IntPtr hWnd);
    }
}