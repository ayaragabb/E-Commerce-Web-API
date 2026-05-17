using Ecommerce.Services.Abstraction;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Presentation.Attributes
{
    public class RedisCachAttribute : ActionFilterAttribute
    {
        private readonly int _dur;

        public RedisCachAttribute(int dur = 5)
        {
            _dur = dur;
        }
        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            // steps to implemnt this attribute 

            // 1- Get obj CachServise from DI Container
            var cachService = context.HttpContext.RequestServices.GetRequiredService<ICachService>();
            // create CachKey Base on RegustPath & QuaryParams

            var cachKey = CreateKey(context.HttpContext.Request);

            // 2- Check If Data Exsit in Cach
            var data = await cachService.GetAsync(cachKey);
            // 3- If Data Exist in Cach , return Cach Data , and Skip Execute Next Endpoint Or ActionFilter
            if (data is not null)
            {
                context.Result = new ContentResult()
                {
                    Content = data,
                    ContentType = "application/json",
                    StatusCode = StatusCodes.Status200OK
                };


                return;
            }

            // 4- If Data not Exist in Cach , Execute Endpoint Or ActionFilte00 ,

            var ExecutedContext= await next.Invoke();// invoky return result that back from executed Endpoint

            if(ExecutedContext.Result is OkObjectResult result) //Executed s result is 200Ok means exist data 
            {
                await cachService.setAsync(cachKey,result.Value!,TimeSpan.FromMinutes(_dur));
            }
            // and Store Data in Cach if Response From Endpoint is 200 Ok

        }





        private string CreateKey(HttpRequest request)
        {
            StringBuilder key = new StringBuilder();

            key.Append(request.Path);

            foreach (var item in request.Query.OrderBy(X=> X.Key))
            {
                key.Append($"|{item.Key}-{item.Value}");
            }

            return key.ToString();
        }
    }
}
