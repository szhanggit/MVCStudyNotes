using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAppFilter
{
    /// <summary>
    /// methodHandler 的摘要说明
    /// </summary>
    public class methodHandler : IHttpHandler
    {

        public void ProcessRequest(HttpContext context)
        {
            //if (context.Request.RequestType.ToString() == "GET" || context.Request.HttpMethod.ToString() == "GET")
            //{
            //    context.Response.ContentType = "text/plain";
            //    context.Response.Write("Please do not use GET request");
            //}

            //Check whether user is authenticated or not    
            //if (!context.Request.IsAuthenticated)
            //{
            //    context.Response.ContentType = "text/plain";
            //    context.Response.Write("Please login to process request");
            //}

            if (context.Request.RawUrl.Contains("xyz"))
            {
                if (context.Request.QueryString.Count < 1)
                {
                    context.Response.ContentType = "text/plain";
                    context.Response.Write("Please provide at least one value through URL");
                }
            }
        }

        public bool IsReusable
        {
            get
            {
                return false;
            }
        }
    }
}