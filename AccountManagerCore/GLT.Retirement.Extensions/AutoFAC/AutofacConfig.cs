using Autofac;
using Autofac.Extras.DynamicProxy;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Test.Retirement.Extensions.AutoFAC
{
    public class AutofacConfig : Autofac.Module
    {
        protected override void Load(ContainerBuilder builder)
        {
            #region 服务注入
            //获取DLL跟层目录 即到bin目录
            var basePath = AppContext.BaseDirectory;
            //获取业务层的DLL路径
            var servicesDllFile = Path.Combine(basePath, "Test.Retirement.Services.dll");
            //获取仓储层的DLL路径
            var repositoryDllFile = Path.Combine(basePath, "Test.Retirement.Repository.dll");
            //判断业务和仓储路径是否存在DLL文件
            if (!(File.Exists(servicesDllFile) && File.Exists(repositoryDllFile)))
            {
                var msg = "Repository.dll和Services.dll 丢失,重新生成复制进BIN文件夹";
                //Logger.GetCurent(Logger.LogLevel.Error).Log("错误消息", msg);
                throw new Exception(msg);
            }
            //单独注入接口类的
            //builder.RegisterType<实现类>().As<接口类>().InstancePerDependency();
            //注入无接口
            //builder.RegisterType<实现类>().AsSelf().InstancePerRequest().PropertiesAutowired();AddSingleton

            // 获取 Service.dll 程序集服务，并注册
            var assemblysServices = Assembly.LoadFrom(servicesDllFile);
            builder.RegisterAssemblyTypes(assemblysServices)
                      .AsImplementedInterfaces()
                      .InstancePerDependency()
                      .PropertiesAutowired()
                      .InstancePerDependency()
                      .EnableInterfaceInterceptors();//引用Autofac.Extras.DynamicProxy;

            // 获取 Repository.dll 程序集服务，并注册
            var assemblysRepository = Assembly.LoadFrom(repositoryDllFile);
            builder.RegisterAssemblyTypes(assemblysRepository)
                          .AsImplementedInterfaces()
                          .InstancePerDependency();

            #endregion 服务注入
        }
    }
}
