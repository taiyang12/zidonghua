using Microsoft.AspNetCore.Http;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System.Data;
using Test.Retirement.Common;
using Test.Retirement.Common.CfgHelper;
using Test.Retirement.Common.GetUserinfo;
using Test.Retirement.IRepository.Basic;
using Test.Retirement.IServices.AccountManager.SysManager;
using Test.Retirement.Model.SysEnum;
using Test.Retirement.Model.TableEntity.Main;
using Test.Retirement.Services.Basic;

namespace Test.Retirement.Services.AccountManager.SysManager
{
    public class UpLoadServices : BasicServices, IUpLoadServices
    {
        /// <summary>
        /// 仓储基类
        /// </summary>
        private IBasicRepository _dal;

        /// <summary>
        /// 构造函数(使用构造函数注入方式)
        /// </summary>
        /// <param name="dal"> </param>
        public UpLoadServices(IBasicRepository dal)
        {
            _dal = dal;
            BaseDal = dal;
        }

        #region 上传excel

        public async Task<bool> ImportExcel(IFormFile file, int TypeCode, long Mac, string SeriesNo)
        {
            bool result = false;
            switch (TypeCode)
            {
                case (int)EExportExcel.命令:
                    result = await UploadCommand(file, Mac, SeriesNo);
                    break;

                default:
                    break;
            }
            return result;
        }

        /// <summary>
        /// 命令
        /// </summary>
        /// <param name="file"> </param>
        /// <returns> </returns>
        public async Task<bool> UploadCommand(IFormFile file, long Mac, string SeriesNo)
        {
            List<Commands> stuList = new();
            var dt = ExcelHelper.GetDataTableExcel(file);
            int CommandTypes = 1;

            //开始处理
            foreach (DataRow dr in dt.Rows)
            {
                string Name = dr["指令名称"].ToString();
                if (dr["指令类型"].ToString() == "提示型")
                {
                    CommandTypes = 1;
                }
                if (dr["指令类型"].ToString() == "指令型")
                {
                    CommandTypes = 2;
                }
                if (dr["指令类型"].ToString() == "网络型")
                {
                    CommandTypes = 3;
                }


                int Sort = dr["指令排序"].ToInt();
                string PromptMsg = dr["日期范围"].ToString() == "是" ? "1" : "0";
                int CheckBit = dr["校验位"].ToInt();
                string CheckValue = dr["校验值"].ToString();
                int HorL = dr["高低位"].ToString() == "高位在前" ? 1 : 2;
                string ActName = string.Empty;
                if (CommandTypes != 1)
                {
                    if (HorL == (int)HorLEnum.高位)
                    {
                        ActName = SerialPortTool.GetCombinedHex(dr["指令内容"].ToString().ToUpper(), "H");
                    }
                    else
                    {
                        ActName = SerialPortTool.GetCombinedHex(dr["指令内容"].ToString().ToUpper(), "L");
                    }
                }
                stuList.Add(new Commands
                {
                    Name = Name,
                    ID = YitIdHelper.NextId(),
                    State = 1,
                    CommandType = CommandTypes,
                    ActName = ActName,
                    Sort = Sort,
                    PromptMsg = PromptMsg,
                    CheckBit = CheckBit,
                    CheckValue = CheckValue,
                    HorL = HorL,
                    MachineID = Mac,
                    SeriesNo = SeriesNo,
                });
            }
            var ca = await _dal.Add(stuList);
            return ca > 0;
        }

        #endregion 上传excel

        #region 导出excel

        /// <summary>
        /// 导入excel
        /// </summary>
        /// <param name="TypeCode"> </param>
        /// <returns> </returns>
        public async Task<byte[]> ExportExcel(int TypeCode, long Mac, string SeriesNo)
        {
            byte[] buffer = null;
            switch (TypeCode)
            {
                case (int)EExportExcel.命令:
                    buffer = await ExportCommandExcel(Mac, SeriesNo);
                    break;

                default:
                    break;
            }
            return buffer;
        }

        /// <summary>
        /// 命令项目导出Excel
        /// </summary>
        /// <param name="TypeCode"> </param>
        /// <returns> </returns>
        public async Task<byte[]> ExportCommandExcel(long Mac, string SeriesNo)
        {
            try
            {
                var list = await _dal.Query<Commands>(it => it.State == (int)CommandStateEnum.正常&&it.MachineID==Mac&&it.SeriesNo==SeriesNo);

                IWorkbook wb = new XSSFWorkbook();

                ISheet sheet = wb.CreateSheet("命令项目");

                // 第一行 标题
                IRow row = sheet.CreateRow(0);
                row.CreateCell(0).SetCellValue("指令名称");
                row.CreateCell(1).SetCellValue("指令类型");
                row.CreateCell(2).SetCellValue("指令内容");
                row.CreateCell(3).SetCellValue("指令排序");
                row.CreateCell(4).SetCellValue("日期范围");
                row.CreateCell(5).SetCellValue("校验位");
                row.CreateCell(6).SetCellValue("校验值");
                row.CreateCell(7).SetCellValue("高低位");

                // 第二行 写数据
                int i = 1;
                foreach (var item in list)
                {
                    row = sheet.CreateRow(i);
                    row.CreateCell(0).SetCellValue(item.Name);
                    if (item.CommandType == 1)
                    {
                        row.CreateCell(1).SetCellValue("提示型");
                        row.CreateCell(7).SetCellValue("无");
                    }
                    if (item.CommandType == 2)
                    {
                        row.CreateCell(1).SetCellValue("指令型");
                        row.CreateCell(7).SetCellValue(item.HorL == 1 ? "高位在前" : "低位在前");
                    }
                    if (item.CommandType == 3)
                    {
                        row.CreateCell(1).SetCellValue("网络型");
                    }
                    row.CreateCell(2).SetCellValue(item.ActName);
                    row.CreateCell(3).SetCellValue(item.Sort.ToString());
                    row.CreateCell(4).SetCellValue(item.PromptMsg == "1" ? "是" : "否");
                    row.CreateCell(5).SetCellValue(item.CheckBit.ToString());
                    row.CreateCell(6).SetCellValue(item.CheckValue?.ToString());
                    i++;
                }

                // 写 WorkBook信息到 内存流中
                byte[] buffer = null;
                using (MemoryStream ms = new MemoryStream())
                {
                    wb.Write(ms);
                    buffer = ms.ToArray();
                }
                return buffer;
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion 导出excel
    }
}