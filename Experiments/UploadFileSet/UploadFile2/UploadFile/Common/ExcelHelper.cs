using NPOI.HPSF;
using NPOI.HSSF.UserModel;
using NPOI.HSSF.Util;
using NPOI.SS.UserModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Web;

namespace UploadFile.Common
{
    public class ExcelHelper
    {
        public static DataTable ConvertFiletoDataTable(Stream stream, bool needTrim = true)
        {
            DataTable dataTable = new DataTable();

            if (stream != null)
            {
                ConvertToDataTable(new HSSFWorkbook(stream), dataTable, needTrim);
            }

            return dataTable;
        }

        public static void ConvertToDataTable(HSSFWorkbook workbook, DataTable dt, bool needTrim = false)
        {
            if (workbook == null)
            {
                throw new ArgumentNullException("workbook is null");
            }
            if (dt == null)
            {
                throw new ArgumentNullException("dt is null");
            }
            if (workbook == null || dt == null)
            {
                throw new ArgumentNullException("workbook or dt is null");
            }

            HSSFSheet sheet = (HSSFSheet)workbook.GetSheetAt(0);
            HSSFRow firstrow = (HSSFRow)sheet.GetRow(sheet.FirstRowNum);
            for (int i = 0; i < firstrow.Cells.Count; i++)
            {
                dt.Columns.Add(firstrow.GetCell(i).ToString().Trim());
            }

            if (sheet.LastRowNum > sheet.FirstRowNum)
            {
                for (int i = sheet.FirstRowNum + 1; i <= sheet.LastRowNum; i++)
                {
                    HSSFRow row = (HSSFRow)sheet.GetRow(i);

                    if (row != null)
                    {
                        DataRow dr = dt.NewRow();

                        bool hasValue = false;
                        for (int j = 0; j < dt.Columns.Count; j++)
                        {
                            HSSFCell cell = (HSSFCell)row.GetCell(j);
                            if (cell == null || (cell != null && string.IsNullOrWhiteSpace(cell.ToString().Trim())))
                            {
                                dr[j] = null;
                            }
                            else
                            {
                                if (cell.CellType == CellType.Numeric && cell.CellStyle.DataFormat == 14) // m/d/yy
                                {
                                    dr[j] = cell.DateCellValue.ToString("yyyy/MM/dd");
                                }
                                else if (cell.CellType == CellType.Numeric && DateUtil.IsCellDateFormatted(cell))
                                {
                                    dr[j] = needTrim ? cell.DateCellValue.ToString().Trim() : cell.DateCellValue.ToString();
                                }
                                else
                                {
                                    dr[j] = needTrim ? cell.ToString().Trim() : cell.ToString();
                                }

                                hasValue |= !string.IsNullOrWhiteSpace(dr[j].ToString());
                            }
                        }

                        if (hasValue)
                        {
                            dt.Rows.Add(dr);
                        }
                    }
                }
            }
        }
    }
}