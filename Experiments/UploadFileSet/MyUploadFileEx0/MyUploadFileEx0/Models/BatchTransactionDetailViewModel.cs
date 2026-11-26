using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace MyUploadFileEx0.Models
{
    public class BatchTransactionDetailViewModel
    {
        public long Id { get; set; }
        public long BatchTransactionId { get; set; }
        public string ProgramCode { get; set; }
        public string VoucherNumber { get; set; }
        public string ChildVouchers { get; set; }
        public short TranType { get; set; }
        public int Amount { get; set; }
        public string AmountStr { get; set; }
        public string MerchantCode { get; set; }
        public string ShopCode { get; set; }
        public string TerminalCode { get; set; }
        public int? SettleDate { get; set; }
        public string Reason { get; set; }
        public string ResponseCode { get; set; }
        public string Comment { get; set; }
        public string TranCode { get; set; }
        public string TranCodeRef { get; set; }
        public DateTime? TranRealDateTime { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public string Rsv1 { get; set; }
    }
}