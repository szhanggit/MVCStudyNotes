using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Web;
using System.Xml.Linq;

namespace WebAppHeader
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
            //HttpContext.Current.Request.Browser
            //HttpContext.Current.Request.Headers["Accept-Encoding"]

            //string[] header = context.Request.Headers.AllKeys;
            //if (!header.Contains("name"))
            //{
            //    context.Response.ContentType = "text/plain";
            //    context.Response.Write("Please send name in request header");
            //}
            //else
            //{
            //    string name = context.Request.Headers.Get("name");
            //    context.Response.ContentType = "text/plain";
            //    context.Response.Write("Hi " + name + "! Thanks to send name in HTTP header");
            //}

            string[] header = context.Request.Headers.AllKeys;
            if (header.Contains("Content-Type"))
            {
                if (context.Request.Headers.Get("Content-Type") == "application/json")
                {
                    //Request for JSON data  
                    //TODO: Return JSON data from here from storage  
                    context.Response.ContentType = "text/plain";
                    context.Response.Write(JsonConvert.SerializeObject(name));
                }
                else if (context.Request.Headers.Get("Content-Type") == "application/xml")
                {
                    //Request for XML data  
                    //TODO: Return XML data from here from storage  
                    context.Response.ContentType = "text/plain";
                    XElement xmlElements = new XElement("name", name.Select(i => new XElement("branch", i)));
                    context.Response.Write(xmlElements);
                }
                else
                {
                    context.Response.ContentType = "text/plain";
                    context.Response.Write("requested unknown format");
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