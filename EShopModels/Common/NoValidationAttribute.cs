using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace EShopModels.Common
{
    public class NoValidationAttribute : ValidationAttribute
    { 
        protected override ValidationResult? IsValid(object? value, ValidationContext context)
        { 
            return base.IsValid(value, context);
        }
         
        public override bool IsValid(object? value)
        {
            return base.IsValid(value);
        }
    }

    public class ValidateModelAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        { 
            if (!context.ModelState.IsValid)
            {
                context.Result = new BadRequestObjectResult(context.ModelState);
            }
        } 
    }
}
