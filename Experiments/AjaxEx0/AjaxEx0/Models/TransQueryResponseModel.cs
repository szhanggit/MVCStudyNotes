using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace AjaxEx0.Models
{
    public class TransQueryResponseModel : Result
    {
        public AccountForShopQueryInfo AccountInfo { get; set; }
        public TransactionForShopQueryInfo[] TransationInfo { get; set; }

        public TransQueryResponseModel()
        {
            AccountInfo = new AccountForShopQueryInfo();
        }
    }
}