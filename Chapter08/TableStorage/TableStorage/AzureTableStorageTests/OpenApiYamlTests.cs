using Microsoft.Azure.Functions.Worker.Extensions.OpenApi;
using Microsoft.OpenApi;
using Microsoft.OpenApi.Models;

namespace AzureTableStorageTests;

public class OpenApiYamlTests
{
    [Fact]
    public async Task RendersOpenApiDocumentAsYaml()
    {
        var document = new Document(new OpenApiDocument
        {
            Info = new OpenApiInfo { Title = "Test API", Version = "1.0" },
            Paths = new OpenApiPaths()
        });

        var yaml = await document.RenderAsync(OpenApiSpecVersion.OpenApi3_0, OpenApiFormat.Yaml);

        Assert.Contains("openapi: 3.0", yaml);
        Assert.Contains("title: Test API", yaml);
    }
}
