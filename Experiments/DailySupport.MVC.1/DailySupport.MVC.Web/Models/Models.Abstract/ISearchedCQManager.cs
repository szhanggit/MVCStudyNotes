using DailySupport.MVC.Core.DailySupport.MVC.Core.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DailySupport.MVC.Web.Models.Models.Abstract
{
    public interface ISearchedCQManager
    {
        List<ClientQuotation> GetSearchResult(ICQSearchingConditionView SearchCondition);
        bool UpdateCQList(List<string> cqList, IEnumerable<ClientQuotation> editedCQList, int SelectedBusinessUnitId);
    }
}
