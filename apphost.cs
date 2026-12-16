#:package Aspire.Hosting.AppHost@17.0.1
#:package Aspire.Hosting.Dotnet@17.0.1

var builder = DistributedApplication.CreateBuilder(args);

// Endpoints (https://localhost:44342, http://localhost:12221) come from uscTest/Properties/launchSettings.json.
// The database is SQLite (uscTest/umbraco/Data), so no database resource is needed.
builder.AddDotnetProject("umbraco", "uscTest/uscTest.csproj")
    .WithExternalHttpEndpoints()
    .WithUrlForEndpoint("https", endpoint => new() { Url = "/umbraco", DisplayText = "Backoffice" });

builder.Build().Run();
