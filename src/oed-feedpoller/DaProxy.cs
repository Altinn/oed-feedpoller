// This proxy will not work locally: it needs a DA token and its catchall route answers every path

using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Digdir.Oed.FeedPoller.Interfaces;

namespace Digdir.Oed.FeedPoller;

public class DaProxy
{
    private readonly IDaEventFeedProxyService _daEventFeedProxyService;

    public DaProxy(IDaEventFeedProxyService daEventFeedProxyService)
    {
        _daEventFeedProxyService = daEventFeedProxyService;
    }

    [Function("DaProxy")]
    public async Task<HttpResponseData> RunAsync([HttpTrigger(AuthorizationLevel.Function, "get", Route = "{*any}")] HttpRequestData req)
    {
        return await _daEventFeedProxyService.ProxyRequest(req);
    }
}