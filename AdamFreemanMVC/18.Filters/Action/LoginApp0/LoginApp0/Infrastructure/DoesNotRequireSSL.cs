using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace LoginApp0.Infrastructure
{
    public class DoesNotRequireSSLAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var request = filterContext.HttpContext.Request;
            var response = filterContext.HttpContext.Response;

            if (request.IsSecureConnection)//&& !request.IsLocal
            {
                string redirectUrl = request.Url.ToString().Replace("https:", "http:");
                response.Redirect(redirectUrl);
            }
            else if (!request.IsSecureConnection)//&& !request.IsLocal
            {

            }

            base.OnActionExecuting(filterContext);
        }
    }
}