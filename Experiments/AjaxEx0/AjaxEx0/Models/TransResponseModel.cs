using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace AjaxEx0.Models
{
    public class TransResponseModel : Result
    {
        public string ExternalProductCode { get; set; }
        public string ProductName { get; set; }
        public string VoucherNo { get; set; }
        public string ExpireDateTime { get; set; }
        public string Balance { get; set; }
        public string TransDate { get; set; }
        public string TransTime { get; set; }
        public string TransAmount { get; set; }
        public string ServerTimeDisplay { get; set; }
        public string TransAmountDisplay { get; set; }
        public string BalanceDisplay { get; set; }
    }
}