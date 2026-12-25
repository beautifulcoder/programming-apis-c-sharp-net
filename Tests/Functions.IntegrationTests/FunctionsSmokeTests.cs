using System.Data.Common;
using System.Net;
using System.Net.Http.Json;
using System.Reflection;
using System.Text.Json.Nodes;
using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Containers;
using Testcontainers.Azurite;

namespace Functions.IntegrationTests;

public class FunctionsSmokeTests
{
    [Theory]
    [InlineData("Chapter06", "FunctionsChapter06", "/myapi/products/cars/42", false)]
    [InlineData("Chapter07", "DurableFunctionsChapter07", "/myapi/products/cars/42", true)]
    [InlineData("Chapter08", "AzureTableStorage", "/api/healthz", false)]
    [InlineData("Chapter09", "AuthAndAuthChapter09", "/myapi/products/cars/42", false)]
    public async Task HostRespondsAndDurableOrchestrationCompletes(
        string chapter, string project, string path, bool durable)
    {
        await using var network = new NetworkBuilder().Build();
        await network.CreateAsync();
        await using var azurite = new AzuriteBuilder("mcr.microsoft.com/azure-storage/azurite:3.35.0")
            .WithNetwork(network)
            .WithNetworkAliases("azurite")
            .WithCommand("--disableTelemetry")
            .Build();
        await azurite.StartAsync();

        var storage = new DbConnectionStringBuilder { ConnectionString = azurite.GetConnectionString() };
        var connectionString = $"DefaultEndpointsProtocol=http;AccountName={storage["AccountName"]};AccountKey={storage["AccountKey"]};" +
            "BlobEndpoint=http://azurite:10000/devstoreaccount1;QueueEndpoint=http://azurite:10001/devstoreaccount1;" +
            "TableEndpoint=http://azurite:10002/devstoreaccount1";

        var builder = new ContainerBuilder("mcr.microsoft.com/azure-functions/dotnet-isolated:4-dotnet-isolated10.0")
            .WithNetwork(network)
            .WithPortBinding(80, true)
            .WithEnvironment("AzureWebJobsScriptRoot", "/home/site/wwwroot")
            .WithEnvironment("FUNCTIONS_WORKER_RUNTIME", "dotnet-isolated")
            .WithEnvironment("WEBSITE_HOSTNAME", "localhost")
            .WithEnvironment("AzureWebJobsStorage", connectionString)
            .WithEnvironment("AzureStorageConnectionString", connectionString)
            .WithEnvironment("FUNCTIONS_TELEMETRY_ENABLED", "false")
            .WithEnvironment("AzureFunctionsJobHost__logging__console__isEnabled", "true")
            .WithWaitStrategy(Wait.ForUnixContainer().UntilHttpRequestIsSucceeded(
                request => request.ForPort(80).ForPath(path),
                wait => wait.WithTimeout(TimeSpan.FromSeconds(60))));

        var output = GetOutputDirectory(chapter, project);
        foreach (var file in Directory.EnumerateFiles(output, "*", SearchOption.AllDirectories))
        {
            if (!string.Equals(Path.GetFileName(file), "local.settings.json", StringComparison.OrdinalIgnoreCase))
            {
                var directory = Path.GetDirectoryName(Path.GetRelativePath(output, file))?.Replace('\\', '/');
                var destination = string.IsNullOrEmpty(directory) ? "/home/site/wwwroot" : $"/home/site/wwwroot/{directory}";
                builder = builder.WithResourceMapping(new FileInfo(file), destination);
            }
        }

        await using var host = builder.Build();
        try
        {
            await host.StartAsync();
        }
        catch (Exception exception)
        {
            var (stdout, stderr) = await host.GetLogsAsync();
            throw new InvalidOperationException($"Functions host failed to start:\n{stdout}\n{stderr}", exception);
        }
        using var client = new HttpClient();
        client.BaseAddress = new Uri($"http://{host.Hostname}:{host.GetMappedPublicPort(80)}");
        using var response = await client.GetAsync(path);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        if (chapter == "Chapter08")
        {
            Assert.Equal("Healthy", await response.Content.ReadAsStringAsync());
        }
        else
        {
            var product = await response.Content.ReadFromJsonAsync<JsonObject>();
            Assert.Equal("cars", product!["category"]!.GetValue<string>());
            Assert.Equal(42, product["id"]!.GetValue<int>());
        }

        if (durable)
        {
            await CheckOrchestrationAsync(client, host);
        }
    }

    private static async Task CheckOrchestrationAsync(HttpClient client, IContainer host)
    {
        using var start = await client.PostAsync("/myapi/MyOrchestrator_HttpStart", null);
        if (start.StatusCode != HttpStatusCode.Accepted)
        {
            var (stdout, stderr) = await host.GetLogsAsync();
            throw new InvalidOperationException($"Orchestration start returned {start.StatusCode}:\n{stdout}\n{stderr}");
        }
        var management = await start.Content.ReadFromJsonAsync<JsonObject>();
        var eventUrl = management!["sendEventPostUri"]!.GetValue<string>().Replace("{eventName}", "MyEvent");
        using var sendEvent = await client.PostAsJsonAsync(new Uri(eventUrl).PathAndQuery, new { value = "smoke test" });
        Assert.Equal(HttpStatusCode.Accepted, sendEvent.StatusCode);
        var statusUrl = new Uri(management["statusQueryGetUri"]!.GetValue<string>()).PathAndQuery;

        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(90));
        while (true)
        {
            var status = await client.GetFromJsonAsync<JsonObject>(statusUrl, timeout.Token);
            var runtimeStatus = status!["runtimeStatus"]!.GetValue<string>();
            Assert.NotEqual("Failed", runtimeStatus);
            if (runtimeStatus == "Completed")
            {
                return;
            }
            await Task.Delay(TimeSpan.FromSeconds(1), timeout.Token);
        }
    }

    private static string GetOutputDirectory(string chapter, string project)
    {
        var root = new DirectoryInfo(AppContext.BaseDirectory);
        while (root is not null && !File.Exists(Path.Combine(root.FullName, "ProgrammingAPIs.slnx")))
        {
            root = root.Parent;
        }

        var configuration = typeof(FunctionsSmokeTests).Assembly.GetCustomAttribute<AssemblyConfigurationAttribute>()!.Configuration;
        var projectDirectory = chapter == "Chapter08"
            ? Path.Combine(root!.FullName, chapter, "TableStorage", "TableStorage", project)
            : Path.Combine(root!.FullName, chapter, project);
        return Path.Combine(projectDirectory, "bin", configuration, "net10.0");
    }
}
