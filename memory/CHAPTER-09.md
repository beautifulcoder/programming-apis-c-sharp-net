# Chapter 9: Authentication and authorization

## What is actually in the examples

The Functions app is almost entirely a repeat of Chapter 7. `Function.cs`,
`Function1.cs`, `Product.cs`, `MyOrchestrator.cs`, `Program.cs`, `MyOptions.cs`,
and `host.json` are identical. The HTTP triggers are anonymous, and the app
does not configure token validation or authorization in its own code. The
orchestration is the same as the one described in [Chapter 7](CHAPTER-07.md).

The new `ClientApp` asks `DefaultAzureCredential` for an access token and sends
it as a bearer token to a deployed Azure Functions URL. Its tenant ID, client
ID, and URL are placeholders, so the checked-in client is not ready to run.
`DefaultAzureCredential` tries credentials available in its environment; it
does not magically provide an identity or permissions.

The ID passed in `TokenRequestContext` is a **scope**, not a generic client ID
argument. The correct scope depends on the API registration and credential
flow (for example, an API's `/.default` scope for client credentials). The
API application's ID, the calling application's identity, and the tenant ID
are different concepts. The commented-out `ClientSecretCredential` also
requires a real client identity and secret; never commit that secret.

There is a URL mismatch too: the client targets `/api/Function1`, while this
app's `host.json` changes the route prefix to `/myapi`, making the default
route `/myapi/Function1` unless deployment configuration changes it.

## Local versus Azure

The Functions runtime can run locally without an Azure tenant or client ID.
That only exercises the anonymous functions; it does **not** test an
authenticated API. Azurite can emulate the storage needed by Durable Functions,
but it is not an identity provider. A local API could validate tokens from a
local or remote identity provider if authentication were implemented or
configured separately; this sample does not do that.

Azure App Service's built-in authentication ("Easy Auth") is a separate
platform feature, not present in this project's source. If enabled and
configured to require authentication on a deployed Function App, it can
validate requests before they reach these anonymous triggers. Running Core
Tools locally is not an equivalent test of that platform configuration.
In other words, the book's authentication boundary is Azure's configured
front end, not the function itself: the local functions do not validate the
bearer token, and deploying the code alone does not turn validation on.
End-to-end testing of that particular Azure setup needs an appropriately
configured Function App, identity provider, API permissions, and credentials;
the IDs alone are not sufficient. See Microsoft's
[App Service authentication overview](https://learn.microsoft.com/en-us/azure/app-service/overview-authentication-authorization)
and [local Functions development documentation](https://learn.microsoft.com/en-us/azure/azure-functions/functions-develop-local).

A local identity provider cannot simply be substituted for the placeholders
in the existing `Azure.Identity` client. Using one would require changing the
client's token acquisition and adding or configuring compatible token
validation for the API, rather than exercising the same Azure setup.

## Verification

Both projects in `Chapter09\AuthAndAuthChapter09.sln` built with .NET 10 using
`dotnet build Chapter09\AuthAndAuthChapter09.sln --no-restore`. The build
reported two existing nullable-return warnings in `MyOrchestrator.cs`.

No authenticated end-to-end test was performed and no Azure resources or
identities were created. During the initial check, a local Functions host was
briefly started, then stopped without verifying an HTTP response.

The automated Functions smoke suite now checks the anonymous products endpoint
in a disposable host and Azurite; it does not test authentication. See
[Refactor follow-ups](REFACTOR.md).
