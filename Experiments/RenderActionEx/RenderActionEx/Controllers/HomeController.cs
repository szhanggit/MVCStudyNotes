using RenderActionEx.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using static RenderActionEx.Models.EnumService;

namespace RenderActionEx.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            return View();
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

        public ActionResult Menu()
        {
            List<MenuViewModel> model = new List<MenuViewModel>();
            MenuItem.Reset();
            if (!User.Identity.IsAuthenticated)
            {                
                List<FeatureList> menu = new List<FeatureList> {
                    new FeatureList{ Id = 1, RoleName = "VoucherRedeem"},
                    new FeatureList{ Id = 2, RoleName = "ReverseRedeem"},
                    new FeatureList{ Id = 3, RoleName = "Query"},
                    new FeatureList{ Id = 4, RoleName = "IssuedReport"},
                    new FeatureList{ Id = 5, RoleName = "CirculateReport"},
                    new FeatureList{ Id = 6, RoleName = "RedeemReport"},
                    new FeatureList{ Id = 15, RoleName = "ValidationPassword"},
                };                
                #region Parsing Menu data
                foreach (FeatureList list in menu)
                {
                    Role role = (Role)list.Id;
                    CatalogType catalogType = MenuItem.GetCatalogTypeByRole(role);

                    if (model.Any(x => x.Type == catalogType))
                    {
                        model.Single(x => x.Type == catalogType).Item.Add(MenuItem.GetMenuItemByRole(role));
                    }
                    else
                    {
                        var sdfsdfdsf = MenuItem.GetCatalogNameByRole(role);
                        var assdf = MenuItem.GetMenuItemByRole(role);
                        model.Add(new MenuViewModel()
                        {
                            CatalogName = MenuItem.GetCatalogNameByRole(role),
                            Type = catalogType,
                            Item = new List<MenuItem>() { MenuItem.GetMenuItemByRole(role) }
                        });
                    }
                }
                #endregion
            }
            return View(model);
        }
    }
}