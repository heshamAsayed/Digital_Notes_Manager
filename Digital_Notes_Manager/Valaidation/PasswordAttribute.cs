using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Digital_Notes_Manager.Valaidation
{
    internal class PasswordAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            string? password = value as string;
            if (password == null) 
            {
                if(password.Contains(" "))
                {
                    return new ValidationResult("The Password Can Not Contain Spaces");
                }
                else if(password.Any(char.IsUpper) == false)
                {
                    return new ValidationResult("The Password Must Contain At Least One Uppercase Letter");
                }
                else if(password.Any(char.IsLower) == false)
                {
                    return new ValidationResult("The Password Must Contain At Least One Lowercase Letter");
                }
                else if(password.Any(char.IsDigit) == false)
                {
                    return new ValidationResult("The Password Must Contain At Least One Digit");
                }
                else if(password.Any(ch => !char.IsLetterOrDigit(ch)) == false)
                {
                    return new ValidationResult("The Password Must Contain At Least One Special Character");
                }
                else
                {
                    return ValidationResult.Success;
                }
            } else
            {
                return new ValidationResult("The Password Can Not be Null or Empty");
            }
        }
    }
}
