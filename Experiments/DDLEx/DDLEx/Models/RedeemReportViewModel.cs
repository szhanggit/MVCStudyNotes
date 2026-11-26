using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DDLEx.Models
{
    public class RedeemReportViewModel
    {
        public string ShopCode { get; set; }
        public Dictionary<string, string> ShopList { get; set; }
        public RedeemReportViewModel()
        {
            ShopList = new Dictionary<string, string>();
            ShopList.Add("9999", "All");
            ShopList.Add("0000000001", "Raghav Shoes Showroom");
            ShopList.Add("0000000002", "Phillips Home Appliances");
            ShopList.Add("0000000003", "KM0002");
            ShopList.Add("0000000004", "SHOPPERS STOP THANE");
            ShopList.Add("0000000005", "Shop Clues Shop");
            ShopList.Add("0000000006", "Bata Thane Showroom");
        }
    }
}