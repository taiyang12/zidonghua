using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using Rougamo;
using Rougamo.Context;
using Test.Retirement.Extensions.DI;
using Test.Retirement.IServices.AccountManager.Log;
using Test.Retirement.Model.TableEntity.Main;

namespace Test.Retirement.Extensions.RougamoEx
{
    public class OerateLog : MoAttribute
    {
        private static volatile ILogServices instance = null;//保证instance在所有线程中同步

        //private防止类在外部被实例化
        public static ILogServices Instance()
        {
            if (instance == null)
            {
                instance = ServiceLocator.Instance.GetService<ILogServices>();
            }
            return instance;
        }

        /// <summary>
        /// 方法执行钱
        /// </summary>
        /// <param name="context"></param>
        public override async void OnEntry(MethodContext context)
        {
            try
            {
                LoggerEntity logger = new LoggerEntity();
                logger.LogMethod = context.Method.Name;
                logger.LogURL = context.TargetType.Namespace + "." + context.TargetType.Name;
                logger.LogContent = JsonConvert.SerializeObject(context.Arguments);
                logger.LogTime = DateTime.Now;
                logger.LogState = "开始执行";
                await Instance().InsertLog(logger);
            }
            catch (Exception ex)
            {
            }
        }

        /// <summary>
        /// 方法执行异常
        /// </summary>
        /// <param name="context"></param>
        public override async void OnException(MethodContext context)
        {
            try
            {
                LoggerEntity logger = new LoggerEntity();
                logger.LogMethod = context.Method.Name;
                logger.LogURL = context.TargetType.Namespace + "." + context.TargetType.Name;
                logger.LogContent = context.Exception.Message;
                logger.LogTime = DateTime.Now;
                logger.LogState = "执行异常";
                await Instance().InsertLog(logger);
            }
            catch (Exception ex)
            {
            }
        }

        /// <summary>
        /// 方法退出时，不论方法执行成功还是异常，都会执行
        /// </summary>
        /// <param name="context"></param>
        public override async void OnExit(MethodContext context)
        {
            try
            {
                LoggerEntity logger = new LoggerEntity();
                logger.LogMethod = context.Method.Name;
                logger.LogURL = context.TargetType.Namespace + "." + context.TargetType.Name;
                logger.LogContent = JsonConvert.SerializeObject(context.Arguments);
                logger.LogTime = DateTime.Now;
                logger.LogState = "执行结束";
                await Instance().InsertLog(logger);
            }
            catch (Exception ex)
            {
            }
        }

        /// <summary>
        /// 方法执行成功后
        /// </summary>
        /// <param name="context"></param>
        public override async void OnSuccess(MethodContext context)
        {
            try
            {
                LoggerEntity logger = new LoggerEntity();
                logger.LogMethod = context.Method.Name;
                logger.LogURL = context.TargetType.Namespace + "." + context.TargetType.Name;
                logger.LogContent = JsonConvert.SerializeObject(context.Arguments);
                logger.LogTime = DateTime.Now;
                logger.LogState = "执行成功";
                await Instance().InsertLog(logger);
            }
            catch (Exception ex)
            {
            }
        }
    }
}