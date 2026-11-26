using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace AjaxEx0.Enums
{
    public enum ReportType
    {
        IssuedReport = 1,
        CirculateReport,
        RedeemReport,
        RedeemDetailReport,
        StarbucksByShopSettleReport,
        StarbucksBuyoutSettleReport,
        StarbucksBuyoutExpireSettleReport,
        StarbucksPayAsUsedSettleReport,
        RedeemInMonthReport
    }
}