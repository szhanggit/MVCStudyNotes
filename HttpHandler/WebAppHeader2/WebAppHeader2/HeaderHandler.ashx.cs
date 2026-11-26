using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebAppHeader2
{
    /// <summary>
    /// HeaderHandler 的摘要说明
    /// </summary>
    public class HeaderHandler : IHttpHandler
    {
        public List<string> name = new List<string>();
        public HeaderHandler()
        {
            name.Add("Sourav");
            name.Add("Ram");
            name.Add("Shyam");
        }
        public void ProcessRequest(HttpContext context)
        {
            context.Response.ContentType = "text/plain";
            context.Response.AddHeader("custom", "This is custom header, please ignore it");
            context.Response.Write("Please Check header");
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