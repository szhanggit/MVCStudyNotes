using MyUploadFileEx0.Common;
using MyUploadFileEx0.Services;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Web;
using System.Web.Mvc;

namespace MyUploadFileEx0.Controllers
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
        public JsonResult UploadPost()
        {
            UploadFiles upldFiles = null;
            FilesStatus fileStatus = null;
            HttpFileCollectionBase files = Request.Files;
            HttpPostedFileBase file = files[0];

            try
            {
                if (file.ContentLength > 0)
                {
                    var guid = Guid.NewGuid();
                    Session["ThreadToken"] = guid.ToString();
                    upldFiles = new UploadFiles { files = new FilesStatus[1] };
                    fileStatus = new FilesStatus { status = ExecuteStatus.Fail.ToString(), ProcessGuid = guid.ToString(), type = CommonConsts.ZERO };

                    if (file != null)
                    {
                        TaskDispatchService.Instance.Enqueue(new UploadedBatchTransactionDetailList
                        {
                            Name = guid,
                            Stream = file.InputStream,
                            Status = ExecuteStatus.NotStart
                        });
                    }                    

                    string _FileName = Path.GetFileName(Server.HtmlEncode(file.FileName));
                    string _path = Path.Combine(Server.MapPath("~/UploadedFiles"), _FileName);
                    file.SaveAs(_path);

                    IExecutable executableItem = TaskDispatchService.Instance.QueryStatus(guid);
                    if (executableItem != null)
                    {
                        fileStatus.status = executableItem.Status.ToString();

                        switch (executableItem.Status)
                        {
                            case ExecuteStatus.Fail:
                                fileStatus.type = WebConsts.NEGTIVEONE;
                                break;
                            case ExecuteStatus.Finished:
                                FinishCallBack(guid, fileStatus);
                                break;
                            case ExecuteStatus.NotStart:
                            case ExecuteStatus.Processing:
                                fileStatus.type = CommonConsts.ZERO;
                                fileStatus.progress = WebConsts.ONE;
                                break;
                            default:
                                break;
                        }
                    }
                }
            }
            catch
            {


            }

            var result = fileStatus;
            return Json(result);
        }

        [HttpPost]
        public JsonResult Progress(string pGuid)
        {
            Guid guid = Guid.Empty;
            string guidStr = pGuid;
            UploadFiles files = new UploadFiles { files = new FilesStatus[1] };
            FilesStatus fileStatus = new FilesStatus { status = ExecuteStatus.Fail.ToString(), ProcessGuid = pGuid, type = WebConsts.NEGTIVEONE };

            if (Guid.TryParse(guidStr, out guid))
            {
                IExecutable executableItem = TaskDispatchService.Instance.QueryStatus(guid);
                if (executableItem != null)
                {
                    fileStatus.status = executableItem.Status.ToString();
                    fileStatus.progress = executableItem.Percentage.ToString();
                    fileStatus.ProcessGuid = guidStr;

                    switch (executableItem.Status)
                    {
                        case ExecuteStatus.Fail:
                            fileStatus.type = WebConsts.NEGTIVEONE;
                            break;
                        case ExecuteStatus.Finished:                            
                            FinishCallBack(guid, fileStatus);
                            break;
                        case ExecuteStatus.NotStart:
                        case ExecuteStatus.Processing:
                            fileStatus.type = CommonConsts.ZERO;
                            break;
                        default:
                            break;
                    }
                }
            }

            var result = fileStatus;
            return Json(result);
        }

        private void FinishCallBack(Guid guid, FilesStatus fileStatus)
        {
            var item = TaskDispatchService.Instance.Retrieve(guid) as UploadedBatchTransactionDetailList;
            if (item != null && item.ErrorObject.Messages.Count > 0)
            {
                if (string.IsNullOrEmpty(item.ErrorObject.ErrorMessage))
                {
                    item.ErrorObject.ErrorMessage = "Failed to upload";
                }

                Session[WebConsts.ERRORMESSAGE] = item.ErrorObject;
                //Redirect to an error page to display all of the error info.
            }
            else
            {
                string Data = JsonHelper.SetJsonString(item.BatchTransactionDetail);
                Session["TRANSACTION_SESSION_KEY"] = Data;
            }
            fileStatus.progress = "100";
            fileStatus.type = WebConsts.ONE;
        }
    }
}