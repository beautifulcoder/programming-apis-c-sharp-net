using System.Data.SqlClient;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Cars.Data;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Testcontainers.MsSql;
#if CHAPTER04
using EntryPoint = Program;
#else
using EntryPoint = Cars.Program;
#endif

namespace CarsIntegrationTests;

public class CarsApiSmokeTests : IAsyncLifetime
{
    private readonly MsSqlContainer _sql = new MsSqlBuilder("mcr.microsoft.com/mssql/server:2025-latest")
        .WithEnvironment("MSSQL_MEMORY_LIMIT_MB", "768")
        .Build();
    private WebApplicationFactory<EntryPoint>? _factory;

    public async Task InitializeAsync()
    {
        try
        {
            await _sql.StartAsync();
            await using var connection = new SqlConnection(_sql.GetConnectionString());
            await connection.OpenAsync();
            var script = await File.ReadAllTextAsync(Path.Combine(AppContext.BaseDirectory, "initialize-docker.sql"));
            foreach (var batch in Regex.Split(script, @"^\s*GO\s*$", RegexOptions.Multiline | RegexOptions.IgnoreCase))
            {
                if (!string.IsNullOrWhiteSpace(batch))
                {
                    await using var command = new SqlCommand(batch, connection);
                    await command.ExecuteNonQueryAsync();
                }
            }

            var connectionString = new SqlConnectionStringBuilder(_sql.GetConnectionString()) { InitialCatalog = "Cars" }.ConnectionString;
            _factory = new WebApplicationFactory<EntryPoint>().WithWebHostBuilder(builder =>
                builder.ConfigureTestServices(services =>
                    services.PostConfigure<DbSettings>(settings => settings.DefaultConnection = connectionString)));
        }
        catch
        {
            await _sql.DisposeAsync();
            throw;
        }
    }

    public async Task DisposeAsync()
    {
        try
        {
            if (_factory is not null)
            {
                await _factory.DisposeAsync();
            }
        }
        finally
        {
            await _sql.DisposeAsync();
        }
    }

    [Fact]
    public async Task CarCrudSmokeTest()
    {
        using var client = _factory!.CreateClient();
        var car = new JsonObject
        {
            ["name"] = "Smoke test car",
            ["mpg"] = "30",
            ["cylinders"] = "4",
            ["displacement"] = "100",
            ["horsepower"] = "120",
            ["weight"] = "2400",
            ["acceleration"] = "14",
            ["modelYear"] = "2026",
            ["origin"] = "USA",
            ["is_Deleted"] = 0
        };

        using var create = await client.PostAsJsonAsync("/car", car);
        Assert.Equal(HttpStatusCode.Created, create.StatusCode);
        var created = await create.Content.ReadFromJsonAsync<JsonObject>();
        var id = created!["id"]!.GetValue<int>();
        Assert.True(id > 0);

        var listed = await client.GetFromJsonAsync<JsonArray>("/car");
        Assert.Contains(listed!, item => item!["id"]!.GetValue<int>() == id);
        var fetched = await client.GetFromJsonAsync<JsonObject>($"/car/{id}");
        Assert.Equal("Smoke test car", fetched!["name"]!.GetValue<string>());

#if CHAPTER03
        car.Remove("is_Deleted");
        car["id"] = id;
        car["name"] = "Updated smoke test car";
        using var update = await client.PutAsJsonAsync("/car", car);
        Assert.Equal(HttpStatusCode.NoContent, update.StatusCode);
        fetched = await client.GetFromJsonAsync<JsonObject>($"/car/{id}");
        Assert.Equal("Updated smoke test car", fetched!["name"]!.GetValue<string>());
#endif

        using var delete = await client.DeleteAsync($"/car/{id}");
        Assert.Equal(HttpStatusCode.NoContent, delete.StatusCode);
        listed = await client.GetFromJsonAsync<JsonArray>("/car");
        Assert.DoesNotContain(listed!, item => item!["id"]!.GetValue<int>() == id);
#if CHAPTER03
        using var deletedUpdate = await client.PutAsJsonAsync("/car", car);
        Assert.Equal(HttpStatusCode.NoContent, deletedUpdate.StatusCode);
        await using var connection = new SqlConnection(new SqlConnectionStringBuilder(_sql.GetConnectionString())
        {
            InitialCatalog = "Cars"
        }.ConnectionString);
        await connection.OpenAsync();
        await using var command = new SqlCommand("SELECT is_deleted FROM dbo.Car WHERE id = @id", connection);
        command.Parameters.AddWithValue("@id", id);
        Assert.Equal(1, await command.ExecuteScalarAsync());
        await using var setNull = new SqlCommand("UPDATE dbo.Car SET is_deleted = NULL WHERE id = @id", connection);
        setNull.Parameters.AddWithValue("@id", id);
        await setNull.ExecuteNonQueryAsync();
        using var nullFlagUpdate = await client.PutAsJsonAsync("/car", car);
        Assert.Equal(HttpStatusCode.NoContent, nullFlagUpdate.StatusCode);
        Assert.Equal(DBNull.Value, await command.ExecuteScalarAsync());
#endif
        using var missing = await client.GetAsync("/car/999999");
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }
}
