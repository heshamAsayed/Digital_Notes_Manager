using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Digital_Notes_Manager.Valaidation
{
    internal class FullNameAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            var str = value as string;
            if (!string.IsNullOrWhiteSpace(str) && str.Trim().Contains(" "))
            {
                return ValidationResult.Success;
            }
            return new ValidationResult("Name must contain at least first name and father's name separated by a space.");

        }

    }
}

