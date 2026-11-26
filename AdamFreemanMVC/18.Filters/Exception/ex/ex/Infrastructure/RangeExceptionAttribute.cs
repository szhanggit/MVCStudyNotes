using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ex.Infrastructure
{
    public class RangeExceptionAttribute : FilterAttribute, IExceptionFilter
    {
        public void OnException(ExceptionContext filterContext)
        {

            if (!filterContext.ExceptionHandled && filterContext.Exception is ArgumentOutOfRangeException)
            {

                int val = (int)(((ArgumentOutOfRangeException)filterContext.Exception).ActualValue);
                filterContext.Result = new ViewResult
                {
                    ViewName = "RangeError",
                    ViewData = new ViewDataDictionary<int>(val)
                };
                filterContext.ExceptionHandled = true;

                //filterContext.Result = new RedirectResult("http://localhost:52356/Content/RangeErrorPage.html");
                //filterContext.ExceptionHandled = true;
            }
        }
    }
}