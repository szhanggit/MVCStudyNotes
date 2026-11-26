using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebCookie.Models
{
    public class ConsumerToken
    {
        public string TokenType { get; set; }
        public Guid? TokenValue { get; set; }
        public DateTime? ValidTime { get; set; }
        public Guid VoucherGuid { get; set; }
        public DateTime? CreatedTime { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? UpdatedTime { get; set; }
        public string UpdatedBy { get; set; }
    }
}