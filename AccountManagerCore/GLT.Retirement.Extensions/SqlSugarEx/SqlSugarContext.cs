using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using SqlSugar;
using Test.Retirement.Common.Logger;

namespace Test.Retirement.Extensions.SqlSugarEx
{
    public static class SqlSugarContext
    {
        /// <summary>
        /// 添加数据库连接
        /// </summary>
        /// <param name="services"> </param>
        /// <param name="configuration"> </param>
        /// <param name="section"> </param>
        /// <returns> </returns>
        public static void SqlSugarConnection(this IServiceCollection services, IConfiguration configuration)
        {
            ////获取配置文件的字段
            //var configs = DBInitialize.GetConnectionConfigs();
            //SqlSugarScope sqlSugar = new SqlSugarScope(configs,
            //db =>
            //{
            //    configs.ForEach(C => {
            //        SqlSugarProvider client = db.GetConnection(C.ConfigId);
            //        //单例参数配置，所有上下文生效
            //        client.Aop.OnLogExecuting = (sql, p) =>
            //        {
            //            Loger.GetCurent().Information("SQL执行消息", $"SQL如下：{sql} \r\n参数：{GetParams(p)}" + "\r\n");
            //        };
            //        client.Aop.OnError = (exp) =>
            //        {
            //            Loger.GetCurent().Information("错误消息", $"SQL错误:{exp.Message}\r\nSQL如下：{exp.Sql}" + "\r\n");
            //        };
            //    });
            //}); ;
            //services.AddSingleton<ISqlSugarClient>(sqlSugar);//这边是SqlSugarScope用AddSingleton
            //获取配置文件的字段  单独部署的时候 把这个方法放开 然后把下面的方法注释掉
            var configs = configuration.GetSection("DbConfig").Get<ConnectionConfig>();
            services.AddScoped<ISqlSugarClient>(s =>
            {
                //Scoped用SqlSugarClient
                SqlSugarClient sqlSugar = new SqlSugarClient(new ConnectionConfig()
                {
                    DbType = GetDbType(configs.DbType.ToString()),
                    ConnectionString = configs.ConnectionString,
                    IsAutoCloseConnection = true,
                },
               db =>
               {
                   if (!string.IsNullOrWhiteSpace(configs.IndexSuffix) && configs.IndexSuffix.ToLower() == "true")
                   {
                       //技巧：拿到非ORM注入对象
                       var serviceBuilder = services.BuildServiceProvider();
                       var log = serviceBuilder.GetService<ILoggerFactory>();
                       var sqlSugarLogger = log.CreateLogger<SqlSugarClient>();

                       //单例参数配置，所有上下文生效
                       db.Aop.OnLogExecuting = (sql, p) =>
                       {
                           Loger.GetCurent().Information("SQL执行消息", $"SQL如下：{sql} \r\n参数：{GetParams(p)}" + "\r\n");
                           sqlSugarLogger.LogInformation($"SQL如下：{sql} \r\n参数：{GetParams(p)}" + "\r\n");
                       };
                       db.Aop.OnError = (exp) =>
                       {
                           sqlSugarLogger.LogInformation($"SQL错误:{exp.Message}\r\nSQL如下：{exp.Sql}" + "\r\n");
                       };
                   }
               });
                return sqlSugar;
            });
        }

        public static DbType GetDbType(string name)
        {
            DbType dbType = new DbType();
            switch (name.ToLower())
            {
                case "mysql":
                    dbType = DbType.MySql;
                    break;

                case "sqlserver":
                    dbType = DbType.SqlServer;
                    break;

                default:
                    dbType = DbType.MySql;
                    break;
            }
            return dbType;
        }

        /// <summary>
        /// 获取参数
        /// </summary>
        /// <param name="pars"> </param>
        /// <returns> </returns>
        private static string GetParams(SugarParameter[] pars)
        {
            return pars.Aggregate("", (current, p) => current + $"{p.ParameterName}:{p.Value}, ");
        }
    }
}