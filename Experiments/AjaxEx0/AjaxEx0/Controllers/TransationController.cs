using AjaxEx0.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace AjaxEx0.Controllers
{
    public class TransationController : Controller
    {
        // GET: Transation
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Redeem()
        {
            RedeemViewModel redeemVM = new RedeemViewModel();

            return View(redeemVM);
        }

        [HttpPost]
        public ActionResult Redeem(RedeemViewModel model)
        {
            RedeemViewModel redeemVM = null;// ProcessRedeem(model);
            return View(redeemVM);
        }

        [HttpPost]
        public ActionResult RedeemAjaxGetProductType(string VoucherID, string ShopCode)
        {
            TransQueryViewModel model = new TransQueryViewModel();
            model.IsSuccess = true;
            model.AccountInfo.ProductName = "asdf";
            model.AccountInfo.ProductCode = "adsfadf";
            model.AccountInfo.Status = 2;
            model.AccountInfo.ProductType = 2;
            model.AccountInfo.Balance = 1000;
            model.VoucherNo = "sdfsdfsdf";
            model.AccountInformation = new AccountForShopQueryInfo();
            model.AccountInformation.Status = 2;
            model.AccountInformation.SelectedShopCode = "asdfasdf";
            model.AccountInformation.SelectedShopName = "adsfadf";
            model.AccountInformation.BalanceInitial = 1000;
            model.AccountInformation.LastTranShopName = "l;kj;lkjlkj";
            return PartialView("_RedeemPartialView", model);
        }
    }
}