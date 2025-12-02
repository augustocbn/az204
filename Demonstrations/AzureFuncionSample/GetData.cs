using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace Mind.Az204;

public class GetData
{
    private readonly ILogger<GetData> _logger;

    public GetData(ILogger<GetData> logger)
    {
        _logger = logger;
    }

    [Function("GetData")]
    public IActionResult Run([HttpTrigger(AuthorizationLevel.Anonymous, "get", "post")] HttpRequest req)
    {
        _logger.LogInformation("C# HTTP trigger function processed a request.");
        return new OkObjectResult($"Welcome to Azure Functions! {req.Query["Name"]}");
    }
}