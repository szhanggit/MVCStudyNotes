using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace SwitchLan.Models
{
    public class Registration
    {
        [Display(Name = "FirstName")]
        [Required(ErrorMessageResourceName = "FirstNameRequired")]
        public string FirstName
        {
            get;
            set;
        }
        [Display(Name = "LastName")]
        [Required(ErrorMessageResourceName = "LastNameRequired")]
        public string LastName
        {
            get;
            set;
        }
        [Display(Name = "Email")]
        [Required(ErrorMessageResourceName = "EmailRequired")]
        public string Email
        {
            get;
            set;
        }
        [Display(Name = "Country")]
        [Required(ErrorMessageResourceName = "CountryNameRequired")]
        public string Country
        {
            get;
            set;
        }
    }
}