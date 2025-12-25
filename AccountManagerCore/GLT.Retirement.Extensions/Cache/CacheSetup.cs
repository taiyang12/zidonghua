using Microsoft.Extensions.DependencyInjection;
using SqlSugar;
using SqlSugar.Extensions;
using Test.Retirement.Common.CfgHelper;

namespace Test.Retirement.Extensions.Cache
{
    public static class CacheSetup
    {
        /// <summary>
        /// 注册缓存服务，如有配置 Redis 则启用，没有则启用分布式内存缓存（DistributedMemoryCache）
        /// </summary>
        /// <param name="services"> </param>
        /// <returns> </returns>
        public static IServiceCollection AddCacheSetup(this IServiceCollection services)
        {
            var cacheType = AppSettings.Configuration["Redis:Enabled"];

            // 根据情况，启用 Redis 或 DistributedMemoryCache
            if (cacheType.ObjToBool())
            {
                services.AddSingleton<ICache, RedisCache>();
            }
            else
            {
                // 注册 IMemoryCache 服务
                services.AddMemoryCache();
                services.AddSingleton<ICache, MemoryCache>();
            }

            //更多的缓存实现方式
            return services;
        }
    }
}