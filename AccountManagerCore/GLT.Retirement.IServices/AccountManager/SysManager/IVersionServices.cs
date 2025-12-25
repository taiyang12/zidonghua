using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Retirement.IServices.Basic;
using Test.Retirement.Model.ControlModel;
using Test.Retirement.Model.SearchModel;

namespace Test.Retirement.IServices.AccountManager.SysManager
{
    public interface IVersionServices : IBasicServices
    {
        Task<UIDataGrid> GetVersionData(VersionSearch versionSearch);
    }
}