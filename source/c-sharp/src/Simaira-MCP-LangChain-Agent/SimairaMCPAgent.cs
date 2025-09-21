using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace Simaira.MCP.LangChain.Agent;

public class SimairaMCPAgent
{
    private readonly ILogger<SimairaMCPAgent> _logger;

    public SimairaMCPAgent(ILogger<SimairaMCPAgent> logger)
    {
        _logger = logger;
    }

    [Function("AskSimaira")]
    public IActionResult AskSimaira([HttpTrigger(AuthorizationLevel.Anonymous, "get", "post")] HttpRequest req)
    {
        _logger.LogInformation("C# HTTP trigger function processed a request.");
        return new OkObjectResult("Welcome to Azure Functions!");
    }
}