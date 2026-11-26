using NPOI.HSSF.UserModel;
using NPOI.HSSF.Util;
using NPOI.SS.UserModel;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;

namespace DownloadDynamicGeneratedFile.Infrastructure
{
    public class ExcelHelper2
    {
        private static IWorkbook ReadToWorkbook(string filePath)
        {
            HSSFWorkbook workbook;
            using (FileStream stream = File.OpenRead(filePath))
                workbook = new HSSFWorkbook(stream);
            return workbook;
        }

        public static IWorkbook AddcolumnsToSheet(string filePath, List<string> columnsName, string addColumnSheetName)
        {
            IWorkbook workbook = ReadToWorkbook(filePath);
            return AddColumnToSheet(workbook, columnsName, addColumnSheetName);
        }

        public static IWorkbook AddColumnToSheet(IWorkbook workbook, List<string> columnsName, string addColumnSheetName)
        {
            if (workbook.GetSheet(addColumnSheetName) != null)
            {
                ISheet sheet = workbook.GetSheet(addColumnSheetName);
                IRow headerRow = sheet.GetRow(sheet.FirstRowNum);
                int index = headerRow.Cells.Count;
                var headStyle = GetDefaultHeaderCellStyle(workbook);
                foreach (string column in columnsName)
                {
                    headerRow.CreateCell(index).SetCellValue(string.Format("    {0}    ", column));//If Caption not set, returns the ColumnName value
                    headerRow.Cells.ForEach(c => c.CellStyle = headStyle);
                    index++;
                }
            }

            return workbook;
        }

        public static IWorkbook AddColumnToSheet(IWorkbook workbook, string columnName, int columnIndex, string sheetName)
        {
            ISheet sheet = workbook.GetSheet(sheetName);
            if (sheet != null)
            {
                IRow headerRow = sheet.GetRow(sheet.FirstRowNum);
                int index = headerRow.Cells.Count;

                while (index > columnIndex)
                {
                    headerRow.CopyCell(index - 1, index);
                    index--;
                }
                ICell cell = headerRow.GetCell(columnIndex);
                cell.SetCellValue(string.Format("    {0}    ", columnName));
            }

            return workbook;
        }

        public static void RenderToBrowser(MemoryStream ms, HttpContext context, string fileName)
        {
            fileName = SetFileNameForIe(context, fileName);
            context.Response.AddHeader("Content-Disposition", "attachment;fileName=" + fileName);
            context.Response.ContentType = "application/vnd.ms-excel";
            context.Response.BinaryWrite(ms.ToArray());
        }

        public static MemoryStream WorkbookToStream(IWorkbook workbook)
        {
            MemoryStream ms = new MemoryStream();

            workbook.Write(ms);
            ms.Flush();
            ms.Position = 0;

            return ms;
        }

        public static string SetFileNameForIe(HttpContext context, string fileName)
        {
            if (context.Request.Browser.Browser == "IE")
            {
                fileName = HttpUtility.UrlEncode(fileName);
            }

            return fileName;
        }

        private static ICellStyle GetDefaultHeaderCellStyle(IWorkbook workbook)
        {
            ICellStyle headStyle = workbook.CreateCellStyle();
            headStyle.Alignment = HorizontalAlignment.Center;
            headStyle.FillForegroundColor = HSSFColor.BlueGrey.Index;
            headStyle.FillPattern = FillPattern.SolidForeground;
            IFont font = workbook.CreateFont();
            font.FontName = "Bookman Old Style";
            font.FontHeightInPoints = 11;
            font.Color = HSSFColor.White.Index;
            headStyle.SetFont(font);
            headStyle.BorderBottom = BorderStyle.Thin;
            headStyle.BorderRight = BorderStyle.Thin;
            headStyle.BorderLeft = BorderStyle.Thin;

            return headStyle;
        }
    }
}