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

namespace Test.Retirement.Services.AccountManager.SysManager
{
    public class ControlServices : Basic.BasicServices, IControlServices
    {
        /// <summary>
        /// 仓储基类
        /// </summary>
        private IBasicRepository _dal;

        /// <summary>
        /// 构造函数(使用构造函数注入方式)
        /// </summary>
        /// <param name="dal"> </param>
        public ControlServices(IBasicRepository dal)
        {
            _dal = dal;
            BaseDal = dal;
        }

        public async Task<UIDataGrid> GetUser(UserSearch userSearch)
        {
            var exp = Expressionable.Create<User>();
            exp.AndIF(!string.IsNullOrWhiteSpace(userSearch.UserName), it => it.UserName.Contains(userSearch.UserName) || it.UserMobile.Contains(userSearch.UserMobile));
            var Search = exp.ToExpression();

            //调用方法
            return await _dal.QuerySinglePageAsync(userSearch.page, userSearch.limit, userSearch.CountNo, (user) => new
            {
                UserID = user.UserID,
                UserCode = user.UserCode,
                UserName = user.UserName,
                UserGender = user.UserGender,
                UserMobile = user.UserMobile,
                UserAddress = user.UserAddress,
                UserMail = user.UserMail,
                UserState = user.UserState,
            }, Search, User.OrdeName);
        }

        public async Task<UIDataGrid> GetOtherCmd(CommandsSearch userSearch)
        {
            var exp = Expressionable.Create<OtherCommand>();

            //exp.AndIF(!string.IsNullOrWhiteSpace(userSearch.UserName), it => it.UserName.Contains(userSearch.UserName) || it.UserMobile.Contains(userSearch.UserMobile));
            var Search = exp.ToExpression();

            //调用方法
            return await _dal.QuerySinglePageAsync(1, 10000000, 0, (user) => new
            {
                ID = user.ID,
                CmdName = user.Name,
                ActName = user.ActName,
                CheckBit = user.CheckBit,
                CheckValue = user.CheckValue,
                CommandType=2
            }, Search, OtherCommand.OrdeName);
        }
    }
}