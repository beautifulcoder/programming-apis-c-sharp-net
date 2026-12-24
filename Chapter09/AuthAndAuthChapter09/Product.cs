using FunctionChapter6;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace FunctionsChapter6
{
    public class Products(ILogger<Products> _logger)
    {

        [Function(nameof(Products))]
        public IActionResult Run([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "products/{category:alpha}/{id:int?}")] HttpRequest req,
            string category, int id = 0)
        {
            _logger.LogInformation(
                "C# HTTP trigger function processed a {Method} request to {Path}.",
                req.Method,
                req.Path);
            return new OkObjectResult(new
            {
                category,
                id
            });
        }
    }
}
