using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace AjaxEx0.Models
{
    public class TransQueryViewModel : TransQueryResponseModel
    {
        public string VoucherNo { get; set; }

        public AccountForShopQueryInfo AccountInformation { get; set; }
    }
}