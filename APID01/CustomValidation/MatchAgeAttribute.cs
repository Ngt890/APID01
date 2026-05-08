using APID01.DTOS.Students;
using APID01.Model;
using Microsoft.OpenApi;
using System.ComponentModel.DataAnnotations;

namespace APID01.CustomValidation
{
    public class MatchAgeValidationAttribute :ValidationAttribute
    {
      
       
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            var _st = (StudentCreateEditDTO)validationContext.ObjectInstance; 
            //check in the future 

            if ( _st.DateOfBirth>DateTime.Now)
               return new ValidationResult("Date of birth must be in the past");
            //check actual age 
                     //      2026- 2002 ==24
            int actualAge = DateTime.Now.Year - _st.DateOfBirth.Year;
              //  24!=24
           if (actualAge!=_st.Age)
                return new ValidationResult("Age doesn't match Date of Birth");


            return ValidationResult.Success;
        }
    }
}
