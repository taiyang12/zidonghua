using Microsoft.AspNetCore.Http;
using Microsoft.VisualBasic;
using Novacode;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test.Retirement.Common
{
    public class ExcelHelper
    {
        #region 读取Excel到DataTable

        /// <summary>
        /// 从Excel文件流读取内容
        /// </summary>
        /// <param name="file"> </param>
        /// <param name="sheetName"> </param>
        /// <returns> </returns>
        public static DataTable GetDataTableExcel(IFormFile file)
        {
            DataTable dtTable = new DataTable();
            List<string> rowList = new List<string>();
            ISheet sheet;
            MemoryStream ms = new MemoryStream();
            file.CopyTo(ms);
            ms.Position = 0;
            XSSFWorkbook xssWorkbook = new XSSFWorkbook(ms);
            sheet = xssWorkbook.GetSheetAt(0);
            IRow headerRow = sheet.GetRow(0);
            int cellCount = headerRow.LastCellNum;
            for (int j = 0; j < cellCount; j++)
            {
                ICell cell = headerRow.GetCell(j);
                if (cell == null || string.IsNullOrWhiteSpace(cell.ToString())) continue;
                {
                    dtTable.Columns.Add(cell.ToString());
                }
            }
            for (int i = (sheet.FirstRowNum + 1); i <= sheet.LastRowNum; i++)
            {
                IRow row = sheet.GetRow(i);
                if (row == null)
                    continue;
                if (row.Cells.All(d => d.CellType == CellType.Blank))
                    continue;
                for (int j = row.FirstCellNum; j < cellCount; j++)
                {
                    if (row.GetCell(j) != null)
                    {
                        if (!string.IsNullOrEmpty(row.GetCell(j).ToString()) && !string.IsNullOrWhiteSpace(row.GetCell(j).ToString()))
                        {
                            rowList.Add(row.GetCell(j).ToString());
                        }
                    }
                }
                if (rowList.Count > 0)
                    dtTable.Rows.Add(rowList.ToArray());
                rowList.Clear();
            }

            return dtTable;
        }

        #endregion 读取Excel到DataTable
    }
}