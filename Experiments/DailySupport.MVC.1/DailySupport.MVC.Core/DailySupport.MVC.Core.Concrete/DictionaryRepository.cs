using DailySupport.MVC.Core.DailySupport.MVC.Core.Abstract;
using e = DailySupport.MVC.Core.DailySupport.MVC.Core.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DailySupport.MVC.Core.DailySupport.MVC.Core.Concrete
{
    public class DictionaryRepository : MoveDBRepository, IDictionaryRepository
    {
        private List<e.Dictionary> _list;
        public DictionaryRepository(IMoveDbContext context) : base(context)
        {
            _list = new List<e.Dictionary>();
        }

        public List<e.Dictionary> GetDictionary(string Cateogry)
        {
            _list = this.GetAll<e.Dictionary>().Where(d => d.Category == Cateogry).OrderByDescending(i => i.Id).ToList();
            return _list;
        }
    }
}
