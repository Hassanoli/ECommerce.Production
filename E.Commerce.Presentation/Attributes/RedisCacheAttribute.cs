using E.Commerce.Services.Abstraction;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E.Commerce.Presentation.Attributes
{
    internal class RedisCacheAttribute : ActionFilterAttribute
    {
        private readonly int durationMiutes;
        public RedisCacheAttribute(int DurationMiutes = 5)
        {
            durationMiutes = DurationMiutes;
        }
        #region Other Overrides
        //public override void OnActionExecuted(ActionExecutedContext context)
        //{
        //    base.OnActionExecuted(context);
        //}

        //public override void OnActionExecuting(ActionExecutingContext context)
        //{
        //    base.OnActionExecuting(context);
        //} 
        #endregion

        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            // Key => Request
            // Get Cache Service From DI Container
            var CacheService = context.HttpContext.RequestServices.GetRequiredService<ICacheService>();
            var CacheKey = CreateCacheKey(context.HttpContext.Request);
            // Check if Cache Data Exist
            var CacheValue = await CacheService.GetAsync(CacheKey);
            // if Exists , Return Cached Data and Skip Excuting Of EndPoint
            if (CacheValue is not null)
            {
                context.Result = new ContentResult()
                {
                    Content = CacheValue,
                    ContentType = "application/json",
                    StatusCode = StatusCodes.Status200OK
                };
                return;
            }
            // if Not Exists , Excute EndPoint and Store the Result in Cache if 200 0k Response
            var ExecutedContext = await next.Invoke();
            if(ExecutedContext.Result is OkObjectResult result)
            {
              await CacheService.SetAsync(CacheKey, result.Value , TimeSpan.FromMinutes(durationMiutes));
            }

        }
        // /api/Product
        // /api/Product/?brandId=
        // /api/Product/?typeId=
        // /api/Product/?Search=
        // /api/Product/?sort=
        // /api/Product/?PageSize=
        // /api/Product/?PageIndex=

        private string CreateCacheKey(HttpRequest request)
        {
           StringBuilder Key = new StringBuilder();
            Key.Append(request.Path);  // /api/Product
            foreach (var item in request.Query.OrderBy(X => X.Key))
               Key.Append($"|{item.Key}-{item.Value}"); 
            return Key.ToString();
        }
    }
}
