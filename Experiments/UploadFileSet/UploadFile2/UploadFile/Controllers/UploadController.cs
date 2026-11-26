using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using UploadFile.Common;
using UploadFile.Services;

/*
 https://www.c-sharpcorner.com/article/upload-files-in-asp-net-mvc-5/
     */
namespace UploadFile.Controllers
{
    public class UploadController : Controller
    {
        // GET: Upload
        public ActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public ActionResult UploadFile()
        {
            return View();
        }


        [HttpPost]
        public ActionResult UploadFile(HttpPostedFileBase file)
        {
            try
            {
                if (file.ContentLength > 0)
                {
                    var guid = Guid.NewGuid();
                    var upldFiles = new UploadFiles { files = new FilesStatus[1] };

                    TaskDispatchService.Instance.Enqueue(new UploadedBatchTransactionDetailList
                    {
                        Name = guid,
                        Stream = file.InputStream,
                        Status = ExecuteStatus.NotStart
                    });

                    string _FileName = Path.GetFileName(Server.HtmlEncode(file.FileName));
                    string _path = Path.Combine(Server.MapPath("~/UploadedFiles"), _FileName);
                    file.SaveAs(_path);
                }
                ViewBag.Message = "File Uploaded Successfully!!";
                return View();
            }
            catch
            {
                ViewBag.Message = "File upload failed!!";
                return View();
            }
        }



    }
}