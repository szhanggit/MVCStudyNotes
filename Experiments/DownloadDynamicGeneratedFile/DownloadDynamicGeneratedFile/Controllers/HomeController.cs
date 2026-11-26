using DownloadDynamicGeneratedFile.Infrastructure;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace DownloadDynamicGeneratedFile.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }

        public void download()
        {
            DataTable dt = GetTable();
            var hssfworkbook = ExcelHelper.InitializeWorkbook("Edenred", "Product", "stzhang");
            ExcelHelper.FillHSSFWorkbookWithDataTable(hssfworkbook, dt);
            MemoryStream file = new MemoryStream();
            hssfworkbook.Write(file);

            var filename = string.Format("{0}_{1}.xls", "Product", DateTime.Now.ToString("yyyyMMddHHmmss"));
            Response.ContentType = "application/vnd.ms-excel";
            Response.AddHeader("Content-Disposition", string.Format("attachment;filename={0}", filename));
            Response.Clear();
            Response.BinaryWrite(file.GetBuffer());
            Response.End();
        }

        public void download2()
        {
            bool flag = true;
            string fileName = "BusinessModel";
            string filePath = @"D:\Study\MVCStudyNotes\Experiments\DownloadDynamicGeneratedFile\abc.xls";
            List<string> addColumnName = new List<string>();
            addColumnName.Add("ResellerSoldPrice");
            addColumnName.Add("Merchant Acquirer Fee[%]");
            addColumnName.Add("Voucher Issuer Fee[%]");
            HttpContext Context = System.Web.HttpContext.Current;

            var wookBook = ExcelHelper2.AddcolumnsToSheet(filePath, addColumnName, "QuotationDetail");
            if (flag)
            {
                wookBook = ExcelHelper2.AddColumnToSheet(wookBook, "Face Value Range A~B", 7, "QuotationDetail");
                wookBook = ExcelHelper2.AddColumnToSheet(wookBook, "Sold Price Percentage", 8, "QuotationDetail");
            }
            wookBook = ExcelHelper2.AddColumnToSheet(wookBook, "Sequence", 0, "ChildQuotation");
            ExcelHelper2.RenderToBrowser(ExcelHelper2.WorkbookToStream(wookBook), Context, fileName + ".xls");
        }

        public void download3()
        {
            HttpContext Context = System.Web.HttpContext.Current;
            ExcelHelper3.BatchTransactionTemplate(Context);
        }

        private DataTable GetTable()
        {
            DataTable table = new DataTable();
            table.Columns.Add("Id", typeof(Int32));
            table.Columns.Add("ProductName", typeof(string));
            table.Columns.Add("ProductCode", typeof(string));
            table.Columns.Add("Price", typeof(decimal));
            table.Columns.Add("ProductType", typeof(int));

            // Step 3: here we add rows.
            table.Rows.Add(12, "FriedChicken", "FC00001", 213.23, 1);
            table.Rows.Add(16, "Coak1", "CK000001", 344.23, 2);
            table.Rows.Add(17, "Coak2", "CK000002", 345.23, 2);
            table.Rows.Add(18, "Coak3", "CK000003", 346.23, 2);
            table.Rows.Add(19, "Coak4", "CK000004", 347.23, 2);
            table.Rows.Add(20, "Coak5", "CK000005", 348.23, 2);
            table.Rows.Add(21, "Coak6", "CK000006", 349.23, 2);
            table.Rows.Add(22, "Coak7", "CK000007", 324.23, 2);
            table.Rows.Add(23, "Coak8", "CK000008", 334.23, 2);
            table.Rows.Add(24, "Coak9", "CK000009", 354.23, 2);
            table.TableName = "Drink";

            return table;
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
    }
}