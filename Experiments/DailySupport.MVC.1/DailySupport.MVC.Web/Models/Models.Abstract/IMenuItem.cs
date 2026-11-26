using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DailySupport.MVC.Web.Models.Models.Abstract
{
    public interface IMenuItem
    {
        int MenuItemId { get; set; }
        string LinkText { get; set; }
        string ActionName { get; set; }
        string ControllerName { get; set; }
    }
}
