using FunctionChapter6;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace FunctionsChapter6
{
    public class Function1(IOptions<MyOptions> _options, ILogger<Function1> _logger)
    {

        [Function("Function1")]
        public IActionResult Run([HttpTrigger(AuthorizationLevel.Anonymous, "get", "post")] HttpRequest req)
        {
            _logger.LogInformation(
                "C# HTTP trigger function processed a {Method} request to {Path}.",
                req.Method,
                req.Path);
            return new OkObjectResult(_options.Value.MyReturnProperty);
        }
    }
}
