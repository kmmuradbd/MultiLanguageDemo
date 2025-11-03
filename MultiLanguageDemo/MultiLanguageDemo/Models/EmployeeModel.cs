using MultiLanguageDemo.Resources;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MultiLanguageDemo.Models
{
    public class EmployeeModel
    {
        [Display(Name ="FirstName", ResourceType =typeof(Language))]
        [Required(ErrorMessageResourceType =typeof(Language),ErrorMessageResourceName ="FirstNameRequired")]
        public string FirstName { get; set; }
    }
}