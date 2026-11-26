using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace AjaxEx0.Models
{
    public class RedeemViewModel
    {
        public string VoucherID { get; set; }
        [RegularExpression(pattern: "^(([1-9][0-9]{0,7}|0)[.][0-9]{1,2})|([1-9][0-9]*)$")]
        public decimal TranAmount { get; set; }
        public int ProductType { get; set; }
        public string ShopCode { get; set; }
        public string TransMerchantName { get; set; }
        public string TransShopName { get; set; }
        public string RelationListStr { get; set; }
        public Dictionary<string, string> ShopList { get; set; }
        public TransResponseModel TransResult { get; set; }

        private List<RegexMessageModel> productBasedValidationList = new List<RegexMessageModel>();
        public List<RegexMessageModel> PBValidationList { get { return productBasedValidationList; } }

        private List<RegexMessageModel> valueBasedValidationList = new List<RegexMessageModel>();
        public List<RegexMessageModel> VBValidationList { get { return valueBasedValidationList; } }

        public RedeemViewModel()
        {

        }
    }

    public class ShopProfile
    {
        public string ShopName { get; set; }
        public string ShopCode { get; set; }
        public string ShopKey { get; set; }
    }

    public class RegexMessageModel
    {
        public string RegexStr { get; set; }
        public string MessageStr { get; set; }
    }
}