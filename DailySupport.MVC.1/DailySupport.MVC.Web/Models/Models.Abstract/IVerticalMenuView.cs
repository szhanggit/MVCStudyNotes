using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DailySupport.MVC.Web.Models.Models.Abstract
{
    public interface IVerticalMenuView
    {
        List<IMenuItem> LeftMenuList { get; set; }
        int SelectedMenuId { get; set; }
        int SelectedBUId { get; set; }
    }
}
