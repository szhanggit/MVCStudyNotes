using DailySupport.MVC.Web.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DailySupport.MVC.Web.Models.Models.Abstract
{
    public interface ITopMenuDataView
    {
        int SelectedBusinessUnitId { get; set; }
        int SelectedMenuId { get; set; }
        List<BusinessUnit> BusinessUnitList { get; set; }
    }
}
