using DailySupport.MVC.Web.Models.Models.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DailySupport.MVC.Web.Models.Models.Concrete
{
    public class MenuItem : IMenuItem
    {
        public int MenuItemId { get; set; }
        public string LinkText { get; set; }
        public string ActionName { get; set; }
        public string ControllerName { get; set; }
    }
}