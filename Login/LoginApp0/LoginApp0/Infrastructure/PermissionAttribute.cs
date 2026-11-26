using LoginApp0.Extension;
using LoginApp0.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;

namespace LoginApp0.Infrastructure
{
    public class PermissionAttribute : AuthorizeAttribute
    {
        public List<int> RoleList { get; set; }

        public PermissionAttribute(string roles)
        {
            string[] array = roles.Split(',');
            RoleList = new List<int>();
            foreach (string item in array)
            {
                RoleList.Add(int.Parse(item));
            }
        }

        public PermissionAttribute(Role roles)
        {
            RoleList = new List<int>();

            RoleList.Add((int)roles);
        }

        public override void OnAuthorization(AuthorizationContext filterContext)
        {
            if (RoleList.Count > 0)
            {
                if (HttpContext.Current.User.Identity.IsAuthenticated)
                {
                    var list = JsonConvert.DeserializeObject<List<UserFeature>>(HttpContext.Current.User.Identity.GetClaimByName("UserFeatureList"));

                    if (list.Any(x => RoleList.Contains(x.Id)))
                    {
                        return;
                    }
                    else
                    {
                        HandleUnauthorizedRequest(filterContext);
                    }
                }
                Logout(filterContext);
            }
        }

        protected override void HandleUnauthorizedRequest(AuthorizationContext filterContext)
        {
            var httpContext = filterContext.HttpContext;
            var response = httpContext.Response;

            if (filterContext.HttpContext.Request.IsAjaxRequest())
            {
                response.SuppressFormsAuthenticationRedirect = true;
                filterContext.HttpContext.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                filterContext.Result = new JsonResult() { };
            }
            else
            {
                filterContext.Result = new RedirectResult("~/Account/Logout");
            }
        }
        protected void Logout(AuthorizationContext filterContext)
        {
            var httpContext = filterContext.HttpContext;
            var response = httpContext.Response;

            if (filterContext.HttpContext.Request.IsAjaxRequest())
            {
                response.SuppressFormsAuthenticationRedirect = true;
                filterContext.HttpContext.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                filterContext.Result = new JsonResult() { };
            }
            else
            {
                filterContext.Result = new RedirectResult("~/Account/Logout");
            }
        }
    }
}