using SqlSugar;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Retirement.IRepository.Basic;
using Test.Retirement.IServices.AccountManager.SysManager;
using Test.Retirement.Model.ControlModel;
using Test.Retirement.Model.SearchModel;
using Test.Retirement.Model.TableEntity.Main;
using Test.Retirement.Services.Basic;

namespace Test.Retirement.Services.AccountManager.SysManager
{
    public class VersionServices : BasicServices, IVersionServices
    {
        /// <summary>
        /// 仓储基类
        /// </summary>
        private IBasicRepository _dal;

        /// <summary>
        /// 构造函数(使用构造函数注入方式)
        /// </summary>
        /// <param name="dal"> </param>
        public VersionServices(IBasicRepository dal)
        {
            _dal = dal;
            BaseDal = dal;
        }

        public async Task<UIDataGrid> GetVersionData(VersionSearch versionSearch)
        {
            var exp = Expressionable.Create<Account>();
            exp.AndIF(!string.IsNullOrWhiteSpace(versionSearch.Description), it => it.Description.Contains(versionSearch.Description));
            exp.AndIF(!string.IsNullOrWhiteSpace(versionSearch.Version), it => it.Version.Contains(versionSearch.Version));
            exp.AndIF(!string.IsNullOrWhiteSpace(versionSearch.StartTime) && !string.IsNullOrWhiteSpace(versionSearch.EndTime), it => SqlFunc.Between(it.PublishDate, versionSearch.StartTime, versionSearch.EndTime));
            var Search = exp.ToExpression();

            return await _dal.QuerySinglePageAsync(versionSearch.page, versionSearch.limit, versionSearch.CountNo,

                (version) => new Account
                {
                    AccountID = version.AccountID.SelectAll(),
                }, Search, Account.OrdeName);
        }
    }
}