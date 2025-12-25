using JC.Manager.Model.TableEntity;
using NPOI.SS.Formula.Functions;
using SqlSugar;
using SqlSugar.Extensions;
using System.Reflection.PortableExecutable;
using System.Security.Cryptography;
using Test.Retirement.Common.CfgHelper;
using Test.Retirement.IRepository.AccountManager.Log;
using Test.Retirement.IRepository.Basic;
using Test.Retirement.IServices.AccountManager.Log;
using Test.Retirement.Model.ControlModel;
using Test.Retirement.Model.SearchModel;
using Test.Retirement.Model.SysEnum;
using Test.Retirement.Model.SysModels;
using Test.Retirement.Model.TableEntity.Main;
using Test.Retirement.Services.Basic;
using static NPOI.POIFS.Crypt.CryptoFunctions;
using Machine = Test.Retirement.Model.TableEntity.Main.Machine;

namespace Test.Retirement.Services.AccountManager.Log
{
    public class LogServices : BasicServices, ILogServices
    {
        #region 注入

        /// <summary>
        /// 仓储基类
        /// </summary>
        private IBasicRepository _dal;

        private ILogRepository _logRepository;

        /// <summary>
        /// 构造函数(使用构造函数注入方式)
        /// </summary>
        /// <param name="dal"> </param>
        public LogServices(IBasicRepository dal, ILogRepository logRepository)
        {
            _dal = dal;
            BaseDal = dal;
            _logRepository = logRepository;
        }

        #endregion 注入

        #region 获取数据
        public async Task<UIDataGrid> LogDetail(int Page, int rows, int CountNO, string WorkNo, string PlanSNCode)
        {
            var exp = Expressionable.Create<PlanLog, Machine, User>();

            exp.AndIF(!string.IsNullOrWhiteSpace(PlanSNCode), (log, mac, user) => log.PlanSNCode==PlanSNCode);
            exp.AndIF(!string.IsNullOrWhiteSpace(WorkNo), (log, mac, user) => log.WorkNo== WorkNo);
           
            var Search = exp.ToExpression();

            var da = await _dal.QueryMuchPageAsync<PlanLog, Machine, User, PlanLogModel>(Page, rows, CountNO, (log, mac, user) => new object[] {
                                JoinType.Inner, log.MachineID == mac.ID,
                                JoinType.Inner, log.UserID == user.UserID,
                                }, (log, mac, user) => new PlanLogModel()
                                {
                                    ID = log.ID.SelectAll(),
                                    WorkNo = log.WorkNo,
                                    MachineName = mac.Name,
                                    UserName = user.UserName,
                                }, Search, PlanLog.OrdeName);
            return da;
        }
        public async Task<UIDataGrid> GetLog(LogSearch logger)
        {
            var exp = Expressionable.Create<PlanLog, Machine, User>();
            if (!string.IsNullOrWhiteSpace(logger.StartTime) && !string.IsNullOrWhiteSpace(logger.EndTime))
            {
                var end = Convert.ToDateTime(logger.EndTime).AddDays(1).AddMilliseconds(-1);
                exp.And((log, mac, user) => log.Time >= logger.StartTime.ObjToDate() && log.Time <= end);
            }

            exp.AndIF(!string.IsNullOrWhiteSpace(logger.PlanSNCode), (log, mac, user) => log.PlanSNCode.Contains(logger.PlanSNCode));
            exp.AndIF(!string.IsNullOrWhiteSpace(logger.WorkNo), (log, mac, user) => log.WorkNo.Contains(logger.PlanSNCode));
            exp.AndIF(!string.IsNullOrWhiteSpace(logger.IsOK), (log, mac, user) => log.IsOk == logger.IsOK.ToInt());
            exp.AndIF(!string.IsNullOrWhiteSpace(logger.UserName) && logger.UserName != "0", (log, mac, user) => log.UserID == logger.UserName.ToLong());
            var Search = exp.ToExpression();

            var da = await _dal.QueryMuchPageAsync<PlanLog, Machine, User, PlanLogModel>(logger.page, logger.limit, logger.CountNo, (log, mac, user) => new object[] {
                                JoinType.Inner, log.MachineID == mac.ID,
                                JoinType.Inner, log.UserID == user.UserID,
                                }, (log, mac, user) => new PlanLogModel()
                                {
                                    ID = log.ID.SelectAll(),
                                    WorkNo = log.WorkNo,
                                    MachineName = mac.Name,
                                    UserName = user.UserName,
                                }, Search, PlanLog.OrdeName, (log, mac, user) =>new {log.WorkNo,log.PlanSNCode });
            return da;
        }

        /// <summary>
        /// 获取日志数据
        /// </summary>
        /// <param name="Page"> </param>
        /// <param name="rows"> </param>
        /// <param name="CountNO"> </param>
        /// <param name="LogContent"> </param>
        /// <param name="LogTime"> </param>
        /// <param name="LogRange"> </param>
        /// <returns> </returns>
        public async Task<UIDataGrid> GetLogDataGrid(LogSearch logger)
        {
            var exp = Expressionable.Create<PlanLog, Machine, User>();
            if (!string.IsNullOrWhiteSpace(logger.StartTime) && !string.IsNullOrWhiteSpace(logger.EndTime))
            {
                var end = Convert.ToDateTime(logger.EndTime).AddDays(1).AddMilliseconds(-1);
                exp.And((log, mac, user) => log.Time >= logger.StartTime.ObjToDate() && log.Time <= end);
            }

            exp.AndIF(!string.IsNullOrWhiteSpace(logger.PlanSNCode), (log, mac, user) => log.PlanSNCode.Contains(logger.PlanSNCode));
            exp.AndIF(!string.IsNullOrWhiteSpace(logger.WorkNo), (log, mac, user) => log.WorkNo.Contains(logger.PlanSNCode));
            exp.AndIF(!string.IsNullOrWhiteSpace(logger.IsOK), (log, mac, user) => log.IsOk == logger.IsOK.ToInt());
            exp.AndIF(!string.IsNullOrWhiteSpace(logger.UserName) && logger.UserName != "0", (log, mac, user) => log.UserID == logger.UserName.ToLong());
            var Search = exp.ToExpression();
            /*
             * SELECT 

	`log`.`WorkNo` AS `WorkNo`,
	`log`.PlanSNCode,
	`mac`.`Name` AS `MachineName` ,
	`user`.`UserName` AS `UserName`,
	SendTime
FROM
	`Test_PlanLog` `log`
INNER JOIN `Test_Machine` `mac` ON
	( `log`.`MachineID` = `mac`.`ID` )
INNER JOIN `Sys_User` `user` ON
	( `log`.`UserID` = `user`.`UserID` )


	GROUP BY `log`.`WorkNo`,
	`log`.`PlanSNCode`,`mac`.`Name`,`user`.`UserName` ,SendTime
             */
            var da = await _dal.QueryMuchPageAsync<PlanLog, Machine, User, PlanLogModel>(logger.page, logger.limit, logger.CountNo, (log, mac, user) => new object[] {
                                JoinType.Inner, log.MachineID == mac.ID,
                                JoinType.Inner, log.UserID == user.UserID,
                                }, (log, mac, user) => new PlanLogModel()
                                {
                                    WorkNo=log.WorkNo,
                                    PlanSNCode=log.PlanSNCode,
                                    MachineName = mac.Name,
                                    UserName = user.UserName,
                                    SendTime=log.SendTime
                                }, Search, "log.SendTime DESC", (log, mac, user) => new { log.WorkNo, log.PlanSNCode, mac.Name, user.UserName, log.SendTime });
            return da;
        }

        /// <summary>
        /// 日志写入数据库
        /// </summary>
        /// <param name="logger"> </param>
        /// <returns> </returns>
        public async Task<bool> InsertLog(LoggerEntity logger)
        {
            return await base.Add(logger) > 0;
        }

        #endregion 获取数据
    }
}