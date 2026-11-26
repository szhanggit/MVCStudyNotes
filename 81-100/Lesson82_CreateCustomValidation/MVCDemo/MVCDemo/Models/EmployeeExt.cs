using MVCDemo.Common;
using System;
using System.ComponentModel.DataAnnotations;

namespace MVCDemo.Models
{
    [MetadataType(typeof(EmployeeMetaData))]
    public partial class Employee
    {
    }

    public class EmployeeMetaData
    {
        [StringLength(10, MinimumLength = 5)]
        [Required]
        public string Name { get; set; }

        [Range(1, 100)]
        public int Age { get; set; }

        //[CurrentDate(ErrorMessage = "Hire Date must be less than or equal to Today's Date")]
        [DateRange("01/01/2000")]
        [DisplayFormat(DataFormatString = "{0:d}", ApplyFormatInEditMode = true)]
        public DateTime HireDate { get; set; }
    }
}