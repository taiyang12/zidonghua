using Microsoft.Extensions.DependencyInjection;
using Test.Retirement.Common.GetUserinfo;

namespace Test.Retirement.Extensions.DI
{
    public static class DIRegister
    {
        public static IServiceCollection AddDataService(this IServiceCollection services)
        {
            //return services;

            #region 基础

            services.AddSingleton<IUserInfo, UserInfo>();
            //services.AddSingleton<IMongodb, MongoDBCli>();

            #endregion 基础

            return services;
        }
    }
}