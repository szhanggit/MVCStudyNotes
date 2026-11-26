using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebApp
{
    /// <summary>
    /// ShutdownHandler 的摘要说明
    /// </summary>
    public class ShutdownHandler : IHttpHandler
    {

        public void ProcessRequest(HttpContext context)
        {
            context.Response.ContentType = "text/plain";
            //context.Response.Write("Currently we are down for mantainance");
            context.Response.Write("Currently we are not serving Image file");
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