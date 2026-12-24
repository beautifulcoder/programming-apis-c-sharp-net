using Azure.Identity;
using AzureTableStorage.Extensions;
using AzureTableStorage.Models;
using Microsoft.Azure.Functions.Worker.Extensions.OpenApi.Extensions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

public class Program
{
    public static async Task Main(string[] args)
    {
        var host = new HostBuilder()
            .ConfigureServices((builder, services) =>
            {
                services.AddLogging();
                services.AddHttpClient();
                services.AddMemoryCache();

                services.AddAutoMapper(cfg => { }, typeof(Program));
                services.Configure<MasterFileOptions>(
                    builder.Configuration.GetSection(nameof(MasterFileOptions)));
                services.RegisterStorageTableServices(builder.Configuration);
            })
            .ConfigureFunctionsWorkerDefaults(workerApplication =>
             {
                 workerApplication.UseNewtonsoftJson();
             })
            .Build();

        await host.RunAsync();
    }
}
