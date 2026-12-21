using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;
using Soenneker.Dictionaries.Singletons;
using Soenneker.Extensions.Configuration;
using Soenneker.Extensions.ValueTask;
using Soenneker.HighLevel.Client.Abstract;
using Soenneker.HighLevel.ClientUtil.Abstract;
using Soenneker.HighLevel.OpenApiClient;

namespace Soenneker.HighLevel.ClientUtil;

/// <inheritdoc cref="IHighLevelClientUtil" />
public sealed class HighLevelClientUtil : IHighLevelClientUtil
{
    private static readonly AnonymousAuthenticationProvider _authenticationProvider = new();
    private readonly SingletonDictionary<HighLevelOpenApiClient> _clients;
    private readonly IConfiguration _configuration;

    public HighLevelClientUtil(IHighLevelHttpClient httpClientUtil, IConfiguration configuration)
    {
        _configuration = configuration;
        _clients = new SingletonDictionary<HighLevelOpenApiClient>();
        _clients.SetInitialization(httpClientUtil, CreateClient);
    }

    private static async ValueTask<HighLevelOpenApiClient> CreateClient(IHighLevelHttpClient httpClientUtil, string apiKey, CancellationToken token)
    {
        HttpClient httpClient = await httpClientUtil.Get(apiKey, token)
                                                     .NoSync();

        var adapter = new HttpClientRequestAdapter(_authenticationProvider, httpClient: httpClient);

        return new HighLevelOpenApiClient(adapter);
    }

    public ValueTask<HighLevelOpenApiClient> Get(CancellationToken cancellationToken = default)
    {
        var apiKey = _configuration.GetStringStrict("HighLevel:ApiKey");

        return Get(apiKey, cancellationToken);
    }

    public ValueTask<HighLevelOpenApiClient> Get(string apiKey, CancellationToken cancellationToken = default)
    {
        System.ArgumentException.ThrowIfNullOrWhiteSpace(apiKey);

        return _clients.Get(apiKey, cancellationToken);
    }

    public void Dispose()
    {
        _clients.Dispose();
    }

    public ValueTask DisposeAsync()
    {
        return _clients.DisposeAsync();
    }
}
