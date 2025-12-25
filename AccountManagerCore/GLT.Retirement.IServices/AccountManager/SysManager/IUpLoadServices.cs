using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test.Retirement.IServices.Basic;

namespace Test.Retirement.IServices.AccountManager.SysManager
{
    public interface IUpLoadServices : IBasicServices
    {
        /// <summary>
        /// 上传EXCEL
        /// </summary>
        /// <param name="filePath"> </param>
        /// <param name="fileName"> </param>
        /// <returns> </returns>
        Task<bool> ImportExcel(IFormFile file, int TypeCode, long Mac, string SeriesNo);

        /// <summary>
        /// 导出excel
        /// </summary>
        /// <param name="TypeCode"> </param>
        /// <returns> </returns>
        Task<byte[]> ExportExcel(int TypeCode, long Mac, string SeriesNo);
    }
}