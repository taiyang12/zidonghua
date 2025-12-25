using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Retirement.IRepository.Basic;
using Test.Retirement.Model.ControlModel;

namespace Test.Retirement.IRepository.AccountManager.Log
{
    public interface ILogRepository : IBasicRepository
    {
        #region 数据获取
        /// <summary>
        /// 获取日志
        /// </summary>
        /// <param name="ButtonName"></param>
        /// <returns></returns>
        Task<UIDataGrid> GetLogDataGrid(int Page, int rows, int CountNO, string LogContent, string StartTime, string EndTime, long UserID);
        #endregion
    }
}
