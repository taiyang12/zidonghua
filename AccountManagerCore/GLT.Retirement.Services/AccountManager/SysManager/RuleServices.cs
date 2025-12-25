using Test.Retirement.Common.GetUserinfo;
using Test.Retirement.IRepository.Basic;
using Test.Retirement.IServices.AccountManager.SysManager;
using Test.Retirement.Services.Basic;

namespace Test.Retirement.Services.AccountManager.SysManager
{
    public class RuleServices : BasicServices, IRuleServices
    {
        #region 注入

        private IBasicRepository _dal;

        private IUserInfo _userInfo;

        public RuleServices(IBasicRepository dal, IUserInfo userInfo)
        {
            _dal = dal;
            BaseDal = dal;
            _userInfo = userInfo;
        }

        #endregion 注入

        #region 规则建立

        //public async Task<>

        #endregion 规则建立
    }
}