using NPOI.HPSF;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;

namespace DownloadDynamicGeneratedFile.Infrastructure
{
    public class ExcelHelper
    {
        public static HSSFWorkbook InitializeWorkbook(string company, string subject, string author)
        {
            HSSFWorkbook hssfworkbook = new HSSFWorkbook();
            //create a entry of DocumentSummaryInformation
            DocumentSummaryInformation dsi = PropertySetFactory.CreateDocumentSummaryInformation();
            dsi.Company = company;
            hssfworkbook.DocumentSummaryInformation = dsi;

            //create a entry of SummaryInformation
            SummaryInformation si = PropertySetFactory.CreateSummaryInformation();
            si.Subject = subject;
            si.Author = author;
            si.CreateDateTime = System.DateTime.Now;

            hssfworkbook.SummaryInformation = si;
            return hssfworkbook;
        }

        public static void FillHSSFWorkbookWithDataTable(HSSFWorkbook hssfworkbook, DataTable dt)
        {
            if (dt == null || dt.Rows.Count == 0)
            {
                return;
            }
            if (hssfworkbook == null)
            {
                return;
            }
            ISheet sheet1 = hssfworkbook.CreateSheet("Sheet1");

            //创建标题行
            IRow row = sheet1.CreateRow(0);
            for (int i = 0; i < dt.Columns.Count; i++)
            {
                //TODO:Language
                row.CreateCell(i).SetCellValue(dt.Columns[i].ColumnName);
            }
            IRow datarow;
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                datarow = sheet1.CreateRow(i + 1);
                for (int j = 0; j < dt.Columns.Count; j++)
                {
                    datarow.CreateCell(j).SetCellValue(dt.Rows[i][j].ToString());
                }
            }
        }
    }
}