using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebSessionEx.Models;
using WebSessionEx.Infra;
using System.IO;

namespace WebSessionEx.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            Product p = new Product {
                ProductId = 12, ProductName = "KFC", ProductCode = "K000007", Price = 12.34m, CreateDateTime = DateTime.Now
            };
            string jsonStr = ComExtension.SetJsonString(p);
            //System.Web.HttpContext.Current.Session["AProduct"] = jsonStr;
            Session["AProduct"] = jsonStr;

            /************************/
            string filePath = @"~/Download/EMV_Order_Template.csv";
            string Path = System.Web.HttpContext.Current.Server.MapPath(filePath); //Server.MapPath("~/Data.xml");
            /*D:\Study\MVCStudyNotes\Experiments\WebSessionEx\WebSessionEx\Download\EMV_Order_Template.csv*/

            /************************/
            string path = HttpRuntime.BinDirectory;
            path = HttpRuntime.AppDomainAppPath;
            /*D:\Study\MVCStudyNotes\Experiments\WebSessionEx\WebSessionEx\bin\*/

            /************************/
            string appPath = Request.PhysicalApplicationPath;

            //string str = AppDomain.CurrentDomain.BaseDirectory;
            DirectoryInfo directoryInfo = Directory.GetParent(Directory.GetCurrentDirectory()).Parent;

            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";
            string jsonStr = string.Empty;
            jsonStr = System.Web.HttpContext.Current.Session["AProduct"].ToString();
            Product p = ComExtension.GetJson<Product>(jsonStr);
            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
    }
}