using System.Net;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;

namespace McpServerApp;

public static class GetItems
{
    [Function("GetItems")]
    public static async Task<HttpResponseData> Run(
        [HttpTrigger(AuthorizationLevel.Function, "get", Route = "api/GetItems")] HttpRequestData req)
    {
        var response = req.CreateResponse(HttpStatusCode.OK);
        response.Headers.Add("Content-Type", "application/json; charset=utf-8");

        var mockData = """[{"id":1,"name":"foo"},{"id":2,"name":"bar"}]""";
        await response.WriteStringAsync(mockData);

        return response;
    }
}