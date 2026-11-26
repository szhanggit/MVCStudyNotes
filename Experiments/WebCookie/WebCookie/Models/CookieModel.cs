using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebCookie.Models
{
    public class CookieModel
    {
        public string AccountName { get; set; }
        public string Pwd { get; set; }
        public string IsRemember { get; set; }
        public string ViewToken { get; set; }
    }
}