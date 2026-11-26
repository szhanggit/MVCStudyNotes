using DailySupport.MVC.Web.Models.Models.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DailySupport.MVC.Web.Models.Models.Concrete
{
    public class Menu : IMenu
    {
        public Menu()
        {

        }

        public List<IMenuItem> GetMenuItems()
        {
            var menuItems = new List<IMenuItem>();
            menuItems.Add(new MenuItem() { MenuItemId = 0, LinkText = "TX Monitor", ActionName = "Index", ControllerName = "Home" });
            menuItems.Add(new MenuItem() { MenuItemId = 1, LinkText = "CQ ProjectCode", ActionName = "Index", ControllerName = "CQProjectCode" });

            return menuItems;
        }
    }
}