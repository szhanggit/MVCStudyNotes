using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace ex.Models
{
    public class Appointment
    {
        [Required]
        public string ClientName { get; set; }
        public bool TermsAccepted { get; set; }
    }
}