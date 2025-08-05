using System.Net;
using System.Text.Json;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;

namespace McpServerApp;

public static class Prm
{
    private static readonly object PrmMetadata = new
    {
        resource = "api://mcp-server",
        authorization_servers = new[]
        {
            "https://login.microsoftonline.com/7237b209-b62e-4010-ab1d-5f9db270582c/v2.0"
        },
        scopes_supported = new[] { "MCP.Access" },
        bearer_methods_supported = new[] { "authorization_header" }
    };

    [Function("Prm")]
    public static async Task<HttpResponseData> Run(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get",
            Route = ".well-known/oauth-protected-resource")] HttpRequestData req)
    {
        var response = req.CreateResponse(HttpStatusCode.OK);
        response.Headers.Add("Content-Type", "application/json; charset=utf-8");

        var json = JsonSerializer.Serialize(PrmMetadata, new JsonSerializerOptions
        {
            WriteIndented = true
        });

        await response.WriteStringAsync(json);
        return response;
    }
}