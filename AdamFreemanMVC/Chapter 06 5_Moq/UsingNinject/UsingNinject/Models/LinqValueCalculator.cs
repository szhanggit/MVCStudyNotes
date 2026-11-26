using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace UsingNinject.Models
{
    public class LinqValueCalculator : IValueCalculator
    {
        private IDiscountHelper discounter;
        private static int counter = 0;
        public LinqValueCalculator(IDiscountHelper discountParam)
        {
            discounter = discountParam;
            /*
             https://stackoverflow.com/questions/1159755/where-does-system-diagnostics-debug-write-output-appear
             Ctrl+Alt+O
             */
            System.Diagnostics.Debug.WriteLine(string.Format("Instance {0} created", ++counter));
        }
        public decimal ValueProducts(IEnumerable<Product> products)
        {
            return discounter.ApplyDiscount(products.Sum(p => p.Price));
        }
    }
}