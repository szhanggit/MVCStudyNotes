using DailySupport.MVC.Core.DailySupport.MVC.Core.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace DailySupport.MVC.Core.DailySupport.MVC.Core.Abstract
{
    public interface IClientQuotationRepository
    {
        List<ClientQuotation> GetClientQuotation(Expression<Func<ClientQuotation, bool>> condition);
        void SaveClientQuotation();
        GR_EV_UAT_MOVEEntities Context { get; }
    }
}
