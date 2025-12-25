using Amazon.Runtime.Internal.Util;
using dotless.Core.Parser.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using SixLabors.ImageSharp.ColorSpaces;
using System.Globalization;
using Test.Retirement.Common.CfgHelper;
using Test.Retirement.IServices.AccountManager.SysManager;

namespace Test.Retirement.Web.AccountManager.Controllers
{
    public class ImpExpController : BaseController
    {
        private readonly IUpLoadServices _upLoadServices;

        private readonly ITestPlanServices _testPlanServices;

        private readonly IWebHostEnvironment _env;

        public ImpExpController(IUpLoadServices upLoadServices, ITestPlanServices testPlanServices, IWebHostEnvironment env)
        {
            _upLoadServices = upLoadServices;
            _testPlanServices = testPlanServices;
            _env = env;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> UploadExcel([FromForm] IFormFile file, [FromQuery] int TypeCode, [FromQuery] long Mac, [FromQuery] string SeriesNo)
        {
            if (file.IsNotNull())
            {
                string extName = Path.GetExtension(file.FileName);
                if (!new string[] { ".xls", ".xlsx" }.Contains(extName))
                {
                    return BadResult("请上传Excel文件！");
                }

                var bol = await _upLoadServices.ImportExcel(file, TypeCode, Mac, SeriesNo);
                return Result(bol);
            }

            return BadResult("请上传Excel文件！");
        }

        /// <summary>
        /// 导出excel
        /// </summary>
        /// <param name="TypeCode"> </param>
        /// <returns> </returns>
        public async Task<IActionResult> ExportExcel([FromQuery] int TypeCode, [FromQuery] long Mac, [FromQuery] string SeriesNo)
        {
            var result = await _upLoadServices.ExportExcel(TypeCode, Mac, SeriesNo);
            return Success(File(result, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"{TypeCode}.xlsx"));
        }

        public async Task<IActionResult> GetWord([FromQuery] string WordNo, [FromQuery] string SNCode)
        {
            string webRootPath = _env.WebRootPath;
            string contentRootPath = _env.ContentRootPath;
            string webSiteUrl = string.Empty;
            string webSiteUrlOut = string.Empty;

            webSiteUrl = $"Templates{Path.DirectorySeparatorChar}";
            webSiteUrlOut = $"TemplatesOut{Path.DirectorySeparatorChar}";
            Dictionary<string, object> lst = new Dictionary<string, object>();
            IList<Dictionary<string, object>> mx = new List<Dictionary<string, object>>();
            var data = await _testPlanServices.GetPlanWord(WordNo, SNCode);
            if (data.IsNotNull())
            {
                lst.Add("nowTime", data.NowTime);
                lst.Add("ComStr", data.ComStr);
                lst.Add("Bote", data.Bote);
                lst.Add("WorkNo", data.WorkNo);
                lst.Add("PlanName", data.PlanName);
                lst.Add("Version", data.Version);
                lst.Add("UserCode", data.UserCode);
                lst.Add("UserName", data.UserName);
                lst.Add("Result", data.Result);
                if (data.lstcmds.IsNotNull() && data.lstcmds.Count > 0)
                {
                    foreach (var item in data.lstcmds)
                    {
                        mx.Add(new Dictionary<string, object>
                    {
                           { "Time",item.Times},
                           { "Cmd",item.Cmd},
                           { "Content",item.Content},
                           { "BackValue",item.BackValue},
                           { "CKValue",item.CKValue},
                           { "CKBit",item.CKBit},
                           { "Res",item.Res},
                    });
                    }
                }
                lst.Add("mx", mx);
            }
            else
            {
                return BadResult("无数据!");
            }

            //开始处理所有内容
            string FileName = $"{data.WorkNo}-{data.PlanSNCode}-{DateTime.Now.ToString("yyyy-MM-dd", CultureInfo.GetCultureInfo("zh-CN"))}.docx";
            WordHelper.Export(Path.Combine(webRootPath, webSiteUrl, "测试报告.docx"),
                                  Path.Combine(webRootPath, webSiteUrlOut, FileName),
                                  lst);
            string filePath = Path.Combine(webRootPath, webSiteUrlOut, FileName);

            // // 确保文件路径是相对路径或绝对路径，并且可以访问
            if (!System.IO.File.Exists(filePath))
            {
                return BadResult("未找到文件");
            }

            // 读取文件内容到字节数组
            byte[] fileBytes;
            using (FileStream fileStream = new FileStream(filePath, FileMode.Open))
            {
                using (MemoryStream memoryStream = new MemoryStream())
                {
                    fileStream.CopyTo(memoryStream);
                    fileBytes = memoryStream.ToArray();
                }
            }
            return Success(File(fileBytes, "application/vnd.openxmlformats-officedocument.wordprocessingml.document", FileName), FileName);
        }
    }
}