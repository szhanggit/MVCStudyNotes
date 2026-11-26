using DailySupport.MVC.Core.DailySupport.MVC.Core.Abstract;
using DailySupport.MVC.Core.DailySupport.MVC.Core.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace DailySupport.MVC.Core.DailySupport.MVC.Core.Concrete
{
    public class ClientQuotationRepository : MoveDBRepository, IClientQuotationRepository
    {
        private List<ClientQuotation> _list;
        public ClientQuotationRepository(IMoveDbContext context) : base(context)
        {
            _list = new List<ClientQuotation>();
        }

        public List<ClientQuotation> GetClientQuotation(Expression<Func<ClientQuotation, bool>> condition)
        {
            _list = this.GetAll<ClientQuotation>().Where(condition).OrderByDescending(i => i.Id).ToList();
            return _list;
        }

        public void SaveClientQuotation()
        {
            this.SaveChanges();
        }
    }
}
