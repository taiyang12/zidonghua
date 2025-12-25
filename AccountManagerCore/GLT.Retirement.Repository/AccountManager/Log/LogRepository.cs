using SqlSugar;
using SqlSugar.Extensions;
using System.Security.Cryptography;
using Test.Retirement.IRepository.AccountManager.Log;
using Test.Retirement.Model.ControlModel;
using Test.Retirement.Model.SysModels;
using Test.Retirement.Model.TableEntity.Main;
using Test.Retirement.Repository.Basic;

namespace Test.Retirement.Repository.AccountManager.Log
{
    public class LogRepository : BasicRepository, ILogRepository
    {
        public LogRepository(ISqlSugarClient sqlSugarClient) : base(sqlSugarClient)
        {
        }

        public async Task<UIDataGrid> GetLogDataGrid(int Page, int rows, int CountNO, string LogContent, string StartTime, string EndTime, long UserID)
        {
            //RefAsync<int> totalCount = 0;
            //var data = await DB.Queryable<PlanLog, Machine,User>((log, Mac,use) => new object[] {
            //                    JoinType.Inner, log.MachineID == Mac.ID,log.UserID==use.UserID})
            //                .Where((log, Mac, use) => log.Time >= StartTime.ObjToDate() && log.Time <= Convert.ToDateTime(EndTime).AddDays(1).AddMilliseconds(-1))
            //                .WhereIF(!string.IsNullOrWhiteSpace(LogContent), log => log.BackResult.Contains(LogContent))
            //                .WhereIF(!string.IsNullOrWhiteSpace(LogContent), log => log.BackResult.Contains(LogContent))
            //             .Select((log, Mac, use) => new PlanLogModel()
            //             {
            //                 LogURL = log.LogURL,
            //                 LogID = log.LogID,
            //                 LogTime = log.LogTime,
            //                 LogMethod = log.LogMethod,
            //                 LogContent = log.LogContent,
            //                 LogState = log.LogState,
            //                 MachineName = Mac.,
            //                 UserName = user.Name
            //             }).OrderByDescending(log => log.LogID).ToPageListAsync(Page, rows, totalCount);
            //UIDataGrid uIDataGrid = new UIDataGrid
            //{
            //    code = "0",
            //    count = totalCount.ObjToString(),
            //    data = data
            //};
            UIDataGrid uIDataGrid = new UIDataGrid();
            return uIDataGrid;
        }
    }
}