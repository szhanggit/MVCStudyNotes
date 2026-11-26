using MVCDemo.Common;
using System;
using System.ComponentModel.DataAnnotations;

namespace MVCDemo.Models
{
    [MetadataType(typeof(EmployeeMetaData))]
    public partial class Employee
    {
        [Compare("Email")]
        public string ConfirmEmail { get; set; }
    }
    /*
        At this point you may get this question. 
        Why are we not adding this property to EmployeeMetaData class. 
        This is because EmployeeMetaData class, is used to associate metadata for the properties that are already present in the auto-generated Employee class. 
        The auto-generated Employee class is present in SampleDataModel.Designer.cs file in Models folder. 
        ConfirmEmail property does not exist in auto-generated Employee class. 
        It is a new property that we want to add to Employee model class. 
        ConfirmEmail property is going to be used only for validation. 
        We will not be saving the value of this property to the database table. 
        We will be stroing Emial property value to the database.
    */


    public class EmployeeMetaData
    {
        [StringLength(10, MinimumLength = 5)]
        [RegularExpression(@"^(([A-za-z]+[\s]{1}[A-za-z]+)|([A-Za-z]+))$")]
        [Required]
        public string Name { get; set; }

        [Range(1, 100)]
        public int Age { get; set; }

        //[CurrentDate(ErrorMessage = "Hire Date must be less than or equal to Today's Date")]
        [DateRange("01/01/2000")]
        [DisplayFormat(DataFormatString = "{0:d}", ApplyFormatInEditMode = true)]
        public DateTime HireDate { get; set; }

        [RegularExpression(@"^[\w-\._\+%]+@(?:[\w-]+\.)+[\w]{2,6}$", ErrorMessage = "Please enter a valid email address")]
        public string Email { get; set; }
    }
}