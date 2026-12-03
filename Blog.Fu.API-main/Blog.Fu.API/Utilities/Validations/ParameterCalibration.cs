using Newtonsoft.Json;

using System.ComponentModel.DataAnnotations;

namespace Blog.Fu.API.Utilities.Validations;

internal class MyRequiredAttribute : RequiredAttribute
{


    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        var http = validationContext.GetService<IHttpContextAccessor>()?.HttpContext ?? throw new Exception();
        base.ErrorMessage = "测试";
        return base.IsValid(value, validationContext);
    }
}
