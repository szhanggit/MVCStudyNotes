using DailySupport.MVC.Data.DailySupport.MVC.Utility.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DailySupport.MVC.Data.DailySupport.MVC.Utility.Concrete
{
    public class PropertiesCopyHelper : IPropertiesCopyHelper
    {
        //https://stackoverflow.com/questions/3445784/copy-the-property-values-to-another-object-with-c-sharp/28814556
        public PropertiesCopyHelper()
        {

        }

        public void CopyPropertiesTo<T, TU>(T source, TU dest)
        {
            var sourceProps = typeof(T).GetProperties().Where(x => x.CanRead).ToList();
            var destProps = typeof(TU).GetProperties().Where(x => x.CanWrite).ToList();

            foreach (var sourceProp in sourceProps)
            {
                if (destProps.Any(x => x.Name == sourceProp.Name))
                {
                    var p = destProps.First(x => x.Name == sourceProp.Name);
                    if (p.CanWrite)
                    { // check if the property can be set or no.
                        try { p.SetValue(dest, sourceProp.GetValue(source, null), null); }
                        catch (Exception) { }
                    }
                }
            }
        }
    }
}
