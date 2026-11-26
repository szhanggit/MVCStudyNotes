using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LoginApp0.Models
{
    public class LoginModelRequest
    {
        public string AccountName { get; set; }
        public string AccountPwd { get; set; }
        public bool RememberMe { get; set; }
    }

    public enum CatalogType
    {
        Voucher = 1,
        Report,
        Setting,
    }

    public enum Role
    {
        VoucherRedeem = 1,
        VoucherReverseRedeem=2,
        VoucherQuery=3,
        IssuedReport=4,
        CirculateReport=5,
        RedeemReport=6,
        StarbucksByShopSettleReport = 10,
        StarbucksBuyoutSettleReport,
        StarbucksBuyoutExpireSettleReport,
        StarbucksPayAsUsedSettleReport,
        RedeemInMonthReport,
        ValidationPassword = 7,
    }
}