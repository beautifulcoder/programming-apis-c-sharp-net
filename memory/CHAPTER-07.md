# Chapter 7: Durable Functions Locally

The project targets .NET 10 and configures `AzureWebJobsStorage` as
`UseDevelopmentStorage=true`. The local Durable Functions storage provider needs
Azurite's blob, queue, and table services. The shared container setup and
lifecycle are documented in [Azurite](AZURITE.md).

## Run locally

In another terminal, from the repository root, start the Functions host:

```powershell
cd Chapter07\DurableFunctionsChapter07
& 'C:\Program Files\Microsoft\Azure Functions Core Tools\func.exe' start --port 7071
```

Core Tools 4.17.0 warns that `dotnet run` is preferred for isolated projects,
but `func start` built and ran this example successfully.

## How the orchestration works

1. A GET or POST to `/myapi/MyOrchestrator_HttpStart` schedules a new
   `MyOrchestrator` instance and returns HTTP 202 with management URLs.
2. The orchestrator calls the `SayHello` activity without an input, then waits
   for an external event named `MyEvent`.
3. After the event arrives, it calls `SayHello` again with the event object's
   `value` property and completes. The activity writes to `myfile.txt`,
   overwriting its previous contents.

The Durable Functions runtime manages the scheduling, event delivery, and
orchestration history using Azure Storage services, not Table Storage alone.
It can replay the orchestrator using that history; the activity does the file
I/O. The other HTTP functions are separate examples and are not called by the
orchestrator. This sample uses a local file, not shared durable output storage.

## Exercise the examples

In a separate PowerShell terminal, the ordinary HTTP examples return:

- `http://localhost:7071/myapi/Function`: `Welcome to Azure Functions!`
- `http://localhost:7071/myapi/Function1`: `my value in code`
- `http://localhost:7071/myapi/products/cars/42`: `{"category":"cars","id":42}`

Start an orchestration and send its event using the URLs in the response.
`MyEvent` is delivered by a **second HTTP POST**, not by the initial start
request. The returned `sendEventPostUri` identifies the new instance; replace
`{eventName}` with `MyEvent` and send the event data as a JSON object:

```powershell
$instance = Invoke-RestMethod 'http://localhost:7071/myapi/MyOrchestrator_HttpStart' -Method Post
Invoke-RestMethod $instance.statusQueryGetUri
$eventUri = $instance.sendEventPostUri.Replace('{eventName}', 'MyEvent')
Invoke-WebRequest $eventUri -Method Post -ContentType 'application/json' `
  -Body '{"value":"hello durable world!"}'
Invoke-RestMethod $instance.statusQueryGetUri
```

The status may initially be `Pending` or `Running`; query again until it
becomes `Completed`. On the tested run, starting and raising the event each
returned HTTP 202, the status changed from `Running` to `Completed`, and
`Chapter07\DurableFunctionsChapter07\bin\output\myfile.txt` contained
`hello durable world!`. All three HTTP examples returned HTTP 200.

The automated Functions smoke suite starts an orchestration, sends `MyEvent`,
and waits for completion using disposable containers; see
[Refactor follow-ups](REFACTOR.md).

## Cleanup

See [Azurite](AZURITE.md) for container cleanup and
[runtime cleanup](RUNTIME-CLEANUP.md) for stopping and verifying the host and
worker.
