using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace AjaxEx0.Enums
{
    public class MenuEnum
    {
        public enum CatalogType
        {
            Voucher = 1,
            Report,
            Setting,
        }

        public enum Role
        {
            VoucherRedeem = 1,
            VoucherReverseRedeem,
            VoucherQuery,
            IssuedReport,
            CirculateReport,
            RedeemReport,
            StarbucksByShopSettleReport = 10,
            StarbucksBuyoutSettleReport,
            StarbucksBuyoutExpireSettleReport,
            StarbucksPayAsUsedSettleReport,
            RedeemInMonthReport,
            ValidationPassword,
        }
    }
}