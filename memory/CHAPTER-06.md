# Chapter 6: Azure Functions Locally

The Chapter 6 HTTP functions can run locally without an Azure account,
deployment, Docker, SQL Server, or a storage emulator. The project targets
.NET 10 and uses Azure Functions Core Tools v4.

## Setup and run

Core Tools was installed with winget:

```powershell
winget install --id Microsoft.Azure.FunctionsCoreTools --exact
```

From the repository root, start the Functions host:

```powershell
cd Chapter06\FunctionsChapter06
func start
```

If an existing terminal does not yet recognize `func`, use the executable
directly without opening a new terminal:

```powershell
& 'C:\Program Files\Microsoft\Azure Functions Core Tools\func.exe' start
```

Stop a host started in the foreground with Ctrl+C. Core Tools 4.17.0 warns
that `dotnet run` is preferred for isolated projects, but `func start`
successfully built and ran this project.

## Local endpoints

`host.json` sets the route prefix to `myapi`:

- `http://localhost:7071/myapi/Function` returns `Welcome to Azure Functions!`.
- `http://localhost:7071/myapi/Function1` returns the configured
  `MyReturnProperty`, which defaults to `my value in code`.
- `http://localhost:7071/myapi/products/cars/42` returns
  `{"category":"cars","id":42}`.

The welcome and products endpoints returned HTTP 200 locally. The existing
`local.settings.json` points `AzureWebJobsStorage` at a local emulator, not
Azure; these HTTP examples worked without running that emulator.

The automated Functions smoke suite also checks the products endpoint using a
disposable Functions host and Azurite; see [Refactor follow-ups](REFACTOR.md).

## Cleanup after the book

Once finished with the book, uninstall Core Tools:

```powershell
winget uninstall --id Microsoft.Azure.FunctionsCoreTools --exact
```
