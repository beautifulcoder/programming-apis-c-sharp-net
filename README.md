# Programming APIs with C# and .NET

<a href="https://www.packtpub.com/en-in/product/programming-apis-with-c-and-net-9781803231099"> <img src="https://content.packt.com/_/image/xxlarge/B21998/cover_image.jpg" alt="Programming APIs with C# and .NET" itemprop="url" height="256px" align="right">

This is an independent fork of the [code repository](https://github.com/PacktPublishing/Programming-APIs-with-C-Sharp-and-.NET) for [Programming APIs with C# and .NET](https://www.packtpub.com/en-in/product/programming-apis-with-c-and-net-9781803231099), published by Packt. I am not affiliated with the book's authors; I work on this fork mostly for fun and learning.

**Develop high-performance APIs that ensure seamless application communication and enhanced security**

## What is this book about?
Learn advanced architectural principles and learn how to solve common API development challenges using best practices. This book covers real-world examples to develop your skills in REST and GraphQL API development in .NET.

This book covers the following exciting features:
* Understand core API concepts and how to apply them in .NET projects
* Design RESTful APIs with a focus on scalability
* Build APIs with ASP.NET Core
* Explore alternative options for API development using Azure Functions, including stateful workflows with Durable Functions
* Integrate databases into API projects, ensuring efficient data flow
* Implement security measures such as authentication and authorization
* Deploy APIs to Azure and learn the essentials of cloud integration

If you feel this book is for you, get your [copy](https://a.co/d/6X7LGjr) today!

## Instructions and Navigations

All of the code is organized into folders. For example, Chapter02.

The code will look like the following:

```
{
  "version": "2.0",
  "logging": {
    "applicationInsights": {
      "samplingSettings": {
        "isEnabled": true,
        "excludedTypes": "Request"
      },
      "enableLiveMetricsFilters": true
    }
  },
  "extensions": {
    "http": {
      "routePrefix": "myapi"
    }
  }
}
```

**Following is what you need for this book:**
This book is for .NET developers, software engineers, and backend developers looking to master API development using C# and ASP.NET Core. It caters to those with a basic understanding of C# and familiarity with the .NET ecosystem. Even though no prior experience with API frameworks is required, knowledge of ASP.NET Core will be helpful.

With the following software and hardware list you can run all code files present in the book.

## Software and Hardware List
| Software/ Hardware required | OS required/ Other requirements |
| ------------------------------------ | ----------------------------------- |
| Intermediate C# | Windows |
| Swagger | Windows |
| Basic DevOps | Azure |
| AutoMapper | Windows |
| SQL Server or equivalent | Windows |
| Git | GitHub |

## Local SQL Server for the Cars examples

The Cars APIs in chapters 3, 4, 5 and 8 use a shared SQL Server 2025 Developer
container. Docker must be running, and using the image requires acceptance of
the [SQL Server container license terms](https://mcr.microsoft.com/en-us/artifact/mar/mssql/server/about).
From the repository root in PowerShell, run:

```powershell
.\setup-sqlserver.ps1
```

The script generates a local password in the ignored `.env` file, starts the
container on `127.0.0.1,14333`, creates the `Cars` database and its tables if
needed, and configures .NET user secrets shared by the Cars projects. Run the
APIs in the Development environment to use those secrets. The database starts
empty; the SQL Server volume persists across container restarts. Rerun the
script after starting Docker to start the container and verify its setup.

The local connection trusts the container's self-signed certificate and uses
the `sa` account for convenience; it is not suitable for production. Changing
or deleting `.env` does not change the password already stored in the SQL
Server volume.

The SQL Server 2025 volume is named `programming-apis-cars_sqlserver-data-2025`.

## Unit tests

Run the Cars service and validation unit tests without SQL Server, Azurite, or
Docker:

```powershell
dotnet test ProgrammingAPIs.slnx --filter "FullyQualifiedName~CarsUnitTests"
```

## Integration tests

The six Cars APIs have basic HTTP and SQL Server smoke tests:

```powershell
dotnet test ProgrammingAPIs.slnx --filter "FullyQualifiedName~CarsIntegrationTests" -m:1
```

They start disposable SQL Server containers, use the repository's schema, and
require Docker and acceptance of the SQL Server container license terms.
Running one project at a time limits memory use. Chapter 3 also tests PUT.

The Table Storage integration tests start disposable Azurite containers:

```powershell
dotnet test ProgrammingAPIs.slnx --filter "FullyQualifiedName~TableStorageIntegrationTests" -m:1
```

They require Docker.

The Functions smoke tests run the four Functions hosts in disposable containers:

```powershell
dotnet test Tests\Functions.IntegrationTests\Functions.IntegrationTests.csproj
```

Docker is required; the tests use disposable Azurite storage and do not require
Azure credentials or Functions Core Tools. Chapter 7 exercises a Durable
orchestration; Chapter 9's smoke test does not test authentication.

## Related products
* Building an API Product [[Packt]](https://www.packtpub.com/en-in/product/building-an-api-product-9781837638536) [[Amazon]](https://a.co/d/817lB7v)
* .NET MAUI for C# Developers [[Packt]](https://www.packtpub.com/en-in/product/net-maui-for-c-developers-9781837631520) [[Amazon]](https://a.co/d/gVYwBtC)

## Get to Know the Authors
**Jesse Liberty**
specializes in C#, Git, and building world-class APIs. He hosts the popular *Yet Another Podcast* (https://jesseliberty.com/podcast/) and is the author of more than two dozen best-selling programming books (https://packt.link/FVtEr ). Jesse was a Technical Evangelist for Microsoft, Distinguished Software Engineer at AT&T; Software Architect for PBS, and Vice President of Information Technology at Citibank. He was also on the teaching staff at Brandeis University. Jesse has been a Microsoft MVP for 13 years. Jesse is a recognized expert and has spoken at conferences worldwide. His website is https://jesseliberty.com.

**Joseph Dluzen** 
has been working in C# and associated frameworks for almost 20 years. He is currently in a software architecture role for one of the world’s largest agricultural machine manufacturers. Formerly a senior consultant at Accenture, he has experience in a wide range of industries, including government identity, autonomous vehicle tooling, and enterprise auction management systems.

## Other Books by the Authors
* Git for Programmers [[Packt]](https://www.packtpub.com/en-us/product/git-for-programmers-9781801075732) [[Amazon]](https://a.co/d/g3SXeeS)






