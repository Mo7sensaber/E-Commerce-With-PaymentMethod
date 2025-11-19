using MailChimp.Net.Core;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;
using ServiceAbastraction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presentation.Cash
{
    class CasheAttribute(int DurationByMinute=2): ActionFilterAttribute
    {
        public override async Task OnActionExecutionAsync(ActionExecutingContext context,ActionExecutionDelegate next)
        {
            // Implement caching logic here
            string CashKey= CreateCashKey(context.HttpContext.Request);
            ICashService cashService= context.HttpContext.RequestServices.GetRequiredService<ICashService>();
            var cashvalue =await cashService.GetAsync(CashKey);
            if (cashvalue is not null)
            {
                context.Result = new ContentResult()
                {
                    Content = cashvalue,
                    ContentType = "application/json",
                    StatusCode = StatusCodes.Status200OK
                };
                return;
            }
            var executedContext = await next.Invoke();
            if (executedContext.Result is OkObjectResult objectResult)
            {
                await cashService.SetAsync(CashKey, objectResult.Value, TimeSpan.FromMinutes(DurationByMinute));
            }
            
        }

        private string CreateCashKey(HttpRequest request)
        {
            //{Base}/api/Product?BrandId=5&TypeId=2

            var key = new StringBuilder();
            key.Append(request.Path+'?');
            foreach(var item in request.Query.OrderBy(x => x.Key))
            {
                key.Append($"{item.Key}={item.Value}&");
            }
            return key.ToString();
        }
    }
}
