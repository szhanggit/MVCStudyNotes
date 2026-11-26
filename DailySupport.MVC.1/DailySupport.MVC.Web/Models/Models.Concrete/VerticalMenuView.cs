using DailySupport.MVC.Web.Models.Models.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DailySupport.MVC.Web.Models.Models.Concrete
{
    public class VerticalMenuView : IVerticalMenuView
    {
        public VerticalMenuView()
        {

        }

        public List<IMenuItem> LeftMenuList { get; set; }
        public int SelectedMenuId { get; set; }
        public int SelectedBUId { get; set; }
    }
}