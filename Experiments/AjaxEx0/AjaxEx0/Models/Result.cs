using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace AjaxEx0.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }
        [Display(Name = "交易回應代碼")]
        public string ResponseCode { get; set; }
        [Display(Name = "交易回應訊息")]
        public string ResponseMessage { get; set; }
        public string Description { get; set; }
        public Result()
        {
            IsSuccess = false;
        }
    }
}