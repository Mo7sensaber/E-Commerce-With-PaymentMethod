using Microsoft.AspNetCore.Mvc;
using Shared.ErrorsMiddleWare;

namespace RouteDemo.ValidationFactories
{
    public static class Factories
    {
        public static IActionResult CreateValidationErrorResponse(ActionContext context)
        {
            var errors = context.ModelState.Where(e => e.Value.Errors.Any())
            .Select(e => new ValidationErrorsToReturn
            {
                Field = e.Key,
                Errors = e.Value.Errors.Select(x => x.ErrorMessage)
            });
            var retu = new ValidationToReturn
            {
                Errors = errors
            };
            return new BadRequestObjectResult(retu);
        }
    }
}
