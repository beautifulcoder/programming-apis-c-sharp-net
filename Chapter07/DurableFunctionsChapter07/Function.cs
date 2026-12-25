using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace DurableFunctionsChapter07
{
    public class Function(ILogger<Function> _logger)
    {

        [Function("Function")]
        public IActionResult Run([HttpTrigger(AuthorizationLevel.Anonymous, "get", "post")] HttpRequest req)
        {
            _logger.LogInformation(
                "C# HTTP trigger function processed a {Method} request to {Path}.",
                req.Method,
                req.Path);
            return new OkObjectResult("Welcome to Azure Functions!");
        }
    }
}
