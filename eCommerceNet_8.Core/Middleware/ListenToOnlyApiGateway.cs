using Microsoft.AspNetCore.Http;

namespace eCommerceNet_8.core.Middleware
{
    public class ListenToOnlyApiGateway(RequestDelegate next)
    {
        public async Task InvokeAsync(HttpContext context)
        {
            //Extract specigic header from the request
            var signeHeader = context.Request.Headers["Api-Gateway"];

            //Null means, the request is not comin from the Api Gateway  //503 service Unavailable
            if (signeHeader.FirstOrDefault() is null)
            {
                context.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
                await context.Response.WriteAsync("Sorry, service is unavailable ");
                return;
            }
            else
            {
                await next(context);
            }
        }
    }
}
