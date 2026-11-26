using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace AjaxEx0.Models
{
    public class TransactionForShopQueryInfo
    {
        public string MerchantCode { get; set; }
        public string MerchantName { get; set; }
        public string ShopCode { get; set; }
        public string ShopName { get; set; }
        public int TranAmount { get; set; }
        public int? TranAmountCent { get; set; }
        public string TranCode { get; set; }
        public string TranCodeRef { get; set; }
        public DateTime? TranDateTime { get; set; }
        public string TranResultCode { get; set; }
        public short TranType { get; set; }
        public string TranAmountDisplay { get; set; }
        public string TranDateTimeDisplay { get; set; }
    }
}