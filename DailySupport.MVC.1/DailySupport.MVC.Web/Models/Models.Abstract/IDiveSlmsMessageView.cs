using DailySupport.MVC.Web.Models.Models.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DailySupport.MVC.Web.Models.Models.Abstract
{
    public interface IDiveSlmsMessageView
    {
        List<DiveSlmsMessageView> GetDiveSlmsMessageData(int selectedBUId);
    }
}
