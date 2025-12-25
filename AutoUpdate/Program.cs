using Autofac;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using SqlSugar;
using System.Configuration;
using Test.Retirement.Common.GetUserinfo;
using Test.Retirement.Extensions;
using Test.Retirement.Extensions.AutoFAC;
using Test.Retirement.Model.TableEntity.Main;

namespace AutoUpdate
{
    internal static class Program
    {
        public static Autofac.IContainer Container { get; private set; }

        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        private static void Main(string[] args)
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            //string version = args[0];
            //string account = args[1];
            //string appPath = args[2];
            //MessageBox.Show(version);
            //MessageBox.Show(account);
            //MessageBox.Show(appPath);

            ////var accountinfo = JsonConvert.DeserializeObject<Account>(account);
            //ApplicationConfiguration.Initialize();
            //MessageBox.Show("开始启动了");
            //Application.Run(new AutoUp(version, account, appPath));

            // 创建容器
            var builder = new ContainerBuilder();
            builder.Register(c =>
            {
                var db = new SqlSugarClient(new ConnectionConfig
                {
                    ConnectionString = ConfigurationManager.AppSettings["Connection"].ToString(), //AppSettingsConstVars.DbSqlConnection,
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

            //自动注入
            builder.RegisterModule(new AutofacConfig());

            // 构建容器
            Container = builder.Build();
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            AppInfo.Container = Container;
            Application.Run(Container.ResolveNamed<Form>("AutoUp"));
        }
    }
}