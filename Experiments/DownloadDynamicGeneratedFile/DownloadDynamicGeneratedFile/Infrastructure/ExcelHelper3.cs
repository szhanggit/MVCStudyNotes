using DownloadDynamicGeneratedFile.Models;
using NPOI.HSSF.UserModel;
using NPOI.HSSF.Util;
using NPOI.SS.UserModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;

namespace DownloadDynamicGeneratedFile.Infrastructure
{
    public class ExcelHelper3
    {
        public const string SheetName_PaperVoucherExchangeTime = "Paper Voucher Exchange Time";
        public static void BatchTransactionTemplate(HttpContext context)
        {
            DataSet dataSet = new DataSet();

            DataTable transactionTable = new DataTable("Translation");
            transactionTable.Columns.Add("VoucherNumber");
            transactionTable.Columns.Add("ProgramCode");
            transactionTable.Columns.Add("TranType");
            transactionTable.Columns.Add("Amount");
            transactionTable.Columns.Add("MerchantCode");
            transactionTable.Columns.Add("ShopCode");
            transactionTable.Columns.Add("TerminalCode");
            transactionTable.Columns.Add("SettleDate(yyyy/MM/dd)");
            transactionTable.Columns.Add("TranRealDateTime(yyyy/MM/dd HH:mm:ss)");
            transactionTable.Columns.Add("ExpiryDate(yyyy/MM/dd HH:mm:ss)");
            transactionTable.Columns.Add("Rsv1");
            transactionTable.Columns.Add("Reason");

            DataTable tranTypeTable = new DataTable("TranType");
            tranTypeTable.Columns.Add("TranType");
            tranTypeTable.Columns.Add("TranTypeCode");

            tranTypeTable.Rows.Add("Redemption", "101");
            tranTypeTable.Rows.Add("TrashMoney", "404");
            tranTypeTable.Rows.Add("ReverseExpire", "503");
            tranTypeTable.Rows.Add("Extend", "504");
            tranTypeTable.Rows.Add("DeleteBatchTransaction", "607");
            tranTypeTable.Rows.Add("PullBackToInstock", "608");

            DataTable merchantProgramMappingTable = new DataTable("MerchantProgramMapping");
            merchantProgramMappingTable.Columns.Add("MerchantName");
            merchantProgramMappingTable.Columns.Add("MerchantCode");
            merchantProgramMappingTable.Columns.Add("ProgramCode");

            List<Merchant> merchantList = new List<Merchant> {
                new Merchant{ MerchantName = "KFC", MerchantCode = "00000021", ProgramCode = "00001" },
                new Merchant{ MerchantName = "McDon", MerchantCode = "00000022", ProgramCode = "00001" },
                new Merchant{ MerchantName = "Dumpling", MerchantCode = "00000023", ProgramCode = "00001" },
                new Merchant{ MerchantName = "Buff", MerchantCode = "00000024", ProgramCode = "00001" },
                new Merchant{ MerchantName = "Cheese", MerchantCode = "00000025", ProgramCode = "00001" },
            };

            if (merchantList != null)
            {
                foreach (var merchant in merchantList)
                {
                    merchantProgramMappingTable.Rows.Add(merchant.MerchantName, merchant.MerchantCode, merchant.ProgramCode);
                }
            }

            dataSet.Tables.Add(transactionTable);
            dataSet.Tables.Add(tranTypeTable);
            dataSet.Tables.Add(merchantProgramMappingTable);

            RenderToBrowser(RenderToExcel(dataSet), context, "BatchTransactionTemplate.xls");
        }

        public static MemoryStream RenderToExcel(DataSet dataSet, Dictionary<int, short> columnStyleDictionary = null)
        {
            MemoryStream ms = new MemoryStream();

            using (dataSet)
            {
                IWorkbook workbook = new HSSFWorkbook();

                foreach (DataTable table in dataSet.Tables)
                {
                    ISheet sheet = workbook.CreateSheet(table.TableName);
                    IRow headerRow = sheet.CreateRow(0);

                    // handling header.
                    foreach (DataColumn column in table.Columns)
                    {
                        headerRow.CreateCell(column.Ordinal).SetCellValue(string.Format("    {0}    ", column.Caption));//If Caption not set, returns the ColumnName value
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

                        headerRow.Cells.ForEach(c => c.CellStyle = headStyle);
                    }

                    // handling value.
                    int rowIndex = 1;

                    foreach (DataRow row in table.Rows)
                    {
                        IRow dataRow = sheet.CreateRow(rowIndex);

                        foreach (DataColumn column in table.Columns)
                        {
                            dataRow.CreateCell(column.Ordinal).SetCellValue(row[column].ToString());
                        }

                        rowIndex++;
                    }

                    Dictionary<int, ICellStyle> cellStyleDictionary = new Dictionary<int, ICellStyle>();

                    if (columnStyleDictionary != null && table == dataSet.Tables[0]) //仅仅第一个excel sheet 才应用样式
                    {
                        foreach (int key in columnStyleDictionary.Keys)
                        {
                            ICellStyle cellStyle = workbook.CreateCellStyle();
                            cellStyle.DataFormat = columnStyleDictionary[key];
                            cellStyleDictionary.Add(key, cellStyle);
                        }
                    }

                    for (int i = 0; i < table.Columns.Count; i++)
                    {
                        sheet.AutoSizeColumn(table.Columns[i].Ordinal);

                        if (cellStyleDictionary.ContainsKey(i))
                        {
                            sheet.SetDefaultColumnStyle(i, cellStyleDictionary[i]);
                        }
                    }

                    // Sheet Paper Voucher Exchange Time
                    if (SheetName_PaperVoucherExchangeTime.Equals(table.TableName))
                    {
                        ICellStyle cellStyle = workbook.CreateCellStyle();
                        cellStyle.DataFormat = NpoiDataFormat.Time;

                        // Column Exchange Time
                        for (int i = 1; i <= table.Rows.Count; i++)
                        {
                            sheet.GetRow(i).GetCell(4).CellStyle = cellStyle;
                        }
                        sheet.SetDefaultColumnStyle(4, cellStyle);
                    }
                }

                workbook.Write(ms);
                ms.Flush();
                ms.Position = 0;
            }

            return ms;
        }

        public static void RenderToBrowser(MemoryStream ms, HttpContext context, string fileName)
        {
            fileName = SetFileNameForIe(context, fileName);
            context.Response.AddHeader("Content-Disposition", "attachment;fileName=" + fileName);
            context.Response.ContentType = "application/vnd.ms-excel";
            context.Response.BinaryWrite(ms.ToArray());
        }

        public static string SetFileNameForIe(HttpContext context, string fileName)
        {
            if (context.Request.Browser.Browser == "IE")
            {
                fileName = HttpUtility.UrlEncode(fileName);
            }

            return fileName;
        }
    }
}