using System.Text;
using Azure;
using E_Commerce.Application.Services.InterFace;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace E_Commerce.API.Attributes
{
    public class RedisCachAttribute : ActionFilterAttribute
    {
        private readonly int _dirationInSacond;

        public RedisCachAttribute(int dirationInSacond =90)
        {
            _dirationInSacond = dirationInSacond;
        }
        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            // Get Cache Serive Explexty From CLR (Not From Injenction Directry In Constractor)
            var cashServic = context.HttpContext.RequestServices.GetRequiredService<ICachService>();
            //Ask CLR For Creatint  An Object From "CachService" Explexitly
            var cachKey = CreateCacheKey(context.HttpContext.Request);
            var cacheData = await cashServic.GetAsync(cachKey);
            
            // If Data Exists In Cache-- > Get It From Cache & Skip EndPoint
            if(!string.IsNullOrEmpty(cacheData))
            {
                context.Result = new ContentResult
                {
                    Content = cacheData,
                    ContentType = "application/json",
                    StatusCode= 200
                };
                return;
            }
            // If Data Not Exist In Cache-- > Execute EndPoint Then Cached the Response
            var executedContext = await next.Invoke(); // Execute The EndPoint
            if (executedContext.Result is OkObjectResult { Value: not null } ok)
            {
                await cashServic.SetAsync(cachKey, ok.Value, TimeSpan.FromSeconds(_dirationInSacond));      
            }
        }

        private string CreateCacheKey(HttpRequest request)
        {
            // api/Products?Sort=NameAsc&PageIndex=1&PageSize=5
            // api/Products?Sort=priceAsc&PageIndex=1&PageSize=5
            // api/Products?BrandId=1&PageIndex=1&PageSize=5
            // api/Products?TypeId=1&PageIndex=1&PageSize=5

            var key = new StringBuilder();
            key.Append(request.Path); // api/Products
            if(request.Query.Any())
            {
                key.Append("?");
                foreach(var (k,v) in request.Query.OrderBy(o=>o.Key))
                {
                    key.Append(k).Append("=").Append(v).Append("&");
                }
            }
            return key.ToString();
        }
    }
}
