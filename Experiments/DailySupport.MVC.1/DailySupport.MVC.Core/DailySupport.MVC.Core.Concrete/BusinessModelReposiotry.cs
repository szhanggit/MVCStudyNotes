using DailySupport.MVC.Core.DailySupport.MVC.Core.Abstract;
using DailySupport.MVC.Core.DailySupport.MVC.Core.Entity;
using DailySupport.MVC.Data;
using DailySupport.MVC.Data.DailySupport.MVC.Utility.Class;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DailySupport.MVC.Core.DailySupport.MVC.Core.Concrete
{
    public class BusinessModelReposiotry : MoveDBRepository, IBusinessModelReposiotry
    {
        private List<BusinessModelItem> _itemlist;

        public BusinessModelReposiotry(IMoveDbContext context) : base(context)
        {
            _itemlist = new List<BusinessModelItem>();
        }

        public List<BusinessModelItem> GetBusinessModelItems()
        {
            _itemlist = (from cq in this.GetAll<ClientQuotation>()
                         join bm in this.GetAll<BusinessModel>() on cq.BusinessModelId equals bm.Id
                         join d in this.GetAll<Dictionary>() on bm.DisplayNameId equals d.Id
                         where d.Category == ConstantValueService.BusinessModelName
                         select new BusinessModelItem
                         {
                             DisplayName = d.DisplayName,
                             BusinessModelId = cq.BusinessModelId
                         }).ToList().GroupBy(x => new { x.DisplayName, x.BusinessModelId })
                    .Select(b => new BusinessModelItem {
                    DisplayName = b.Key.DisplayName,
                    BusinessModelId = b.Key.BusinessModelId
                }).ToList();

            return _itemlist;
        }
    }
}
