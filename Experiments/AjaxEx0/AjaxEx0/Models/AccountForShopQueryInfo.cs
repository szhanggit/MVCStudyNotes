using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace AjaxEx0.Models
{
    public class AccountForShopQueryInfo
    {
        public DateTime AcitveFrom { get; set; }
        public DateTime AcitveTo { get; set; }
        public int BalanceAvailable { get; set; }
        public int BalanceFrozen { get; set; }
        public int Balance { get; set; }
        public DateTime? LastTransactionDate { get; set; }
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public byte ProductType { get; set; }
        public int Status { get; set; }
        public string StatusName { get; set; }
        public string SelectedShopCode { get; set; }
        public string SelectedShopName { get; set; }
        public int BalanceInitial { get; set; }
        public string LastTranShopName { get; set; }
    }
}