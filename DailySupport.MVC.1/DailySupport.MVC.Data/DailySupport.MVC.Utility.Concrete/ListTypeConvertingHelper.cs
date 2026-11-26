using DailySupport.MVC.Data.DailySupport.MVC.Utility.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DailySupport.MVC.Data.DailySupport.MVC.Utility.Concrete
{
    public class ListTypeConvertingHelper : IListTypeConvertingHelper
    {
        IPropertiesCopyHelper propertiesCopyHelper;
        public ListTypeConvertingHelper(IPropertiesCopyHelper propertiesCopyHelper)
        {
            this.propertiesCopyHelper = propertiesCopyHelper;
        }

        public void ConvertList<T, TU>(List<T> slist, List<TU> dlist)
        {
            if (slist != null && dlist != null && slist.Count > 0)
            {
                foreach (var s in slist)
                {
                    TU obj = (TU)Activator.CreateInstance(typeof(TU));
                    propertiesCopyHelper.CopyPropertiesTo<T, TU>(s,obj);
                    if (obj != null)
                    {
                        dlist.Add(obj);
                    }
                }
            }
        }
    }
}
