using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Retirement.IServices.Basic;
using Test.Retirement.Model.ControlModel;
using Test.Retirement.Model.SearchModel;
using Test.Retirement.Model.TableEntity.Main;

namespace Test.Retirement.IServices.AccountManager.Log
{
    public interface ILogServices : IBasicServices
    {
        #region 数据获取

        /// <summary>
        /// 获取日志
        /// </summary>
        /// <param name="ButtonName"> </param>
        /// <returns> </returns>
        Task<UIDataGrid> GetLogDataGrid(LogSearch log);

        /// <summary>
        /// 日志明细
        /// </summary>
        /// <param name="Page"></param>
        /// <param name="rows"></param>
        /// <param name="CountNO"></param>
        /// <param name="WorkNo"></param>
        /// <param name="PlanSNCode"></param>
        /// <returns></returns>
        Task<UIDataGrid> LogDetail(int Page, int rows, int CountNO, string WorkNo,string PlanSNCode);

        #endregion 数据获取

        #region 写入数据库

        /// <summary>
        /// 日志写入数据库
        /// </summary>
        /// <param name="logger"> </param>
        /// <returns> </returns>
        Task<bool> InsertLog(LoggerEntity logger);

        #endregion 写入数据库
    }
}