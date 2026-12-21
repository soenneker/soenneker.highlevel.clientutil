using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Soenneker.HighLevel.ClientUtil.Abstract;
using Soenneker.HighLevel.ClientUtil.Registrars;

namespace Soenneker.HighLevel.ClientUtil.Tests;

public sealed class ClientReuseTests
{
    [Test]
    public async Task Credential_changes_preserve_client_isolation(CancellationToken cancellationToken)
    {
        IConfiguration config = new ConfigurationBuilder().AddInMemoryCollection().Build();
        config["HighLevel:ApiKey"] = "first";

        var services = new ServiceCollection();
        services.AddLogging();
        services.AddSingleton(config);
        services.AddHighLevelClientUtilAsScoped();
        await using var provider = services.BuildServiceProvider();
        await using var scope = provider.CreateAsyncScope();
        var util = scope.ServiceProvider.GetRequiredService<IHighLevelClientUtil>();

        var first = await util.Get(cancellationToken);
        config["HighLevel:ApiKey"] = "second";
        var second = await util.Get(cancellationToken);
        if (first == second || first != await util.Get("first", cancellationToken) || second != await util.Get("second", cancellationToken))
            throw new InvalidOperationException("Unexpected client after credential rotation.");
    }
}
