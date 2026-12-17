#:package Aspire.Hosting.AppHost@17.0.1
#:package Aspire.Hosting.Dotnet@17.0.1

var builder = DistributedApplication.CreateBuilder(args);

// Shared key the three sites use to sign uSync.Complete (Publisher) requests to each other.
// Generated on first run and kept in this AppHost's user secrets, so it is never committed.
var syncAppId = "usync-complete-demo";
var syncAppKey = builder.AddParameter("usync-app-key",
    new GenerateParameterDefault { MinLength = 64, Special = false }, secret: true, persist: true);

// Three independent Umbraco sites. Ports come from each project's Properties/launchSettings.json,
// and each has its own SQLite database in its umbraco/Data folder, so no database resource is needed.
AddUmbraco("umbraco-dev", "uscTest/uscTest.csproj");   // https://localhost:44342
AddUmbraco("umbraco-uat", "uscTest2/uscTest2.csproj"); // https://localhost:44343
AddUmbraco("umbraco-prod", "uscTest3/uscTest3.csproj"); // https://localhost:44344

builder.Build().Run();

void AddUmbraco(string name, string projectPath) =>
    builder.AddDotnetProject(name, projectPath)
        .WithEnvironment("uSync__Publisher__Settings__AppId", syncAppId)
        .WithEnvironment("uSync__Publisher__Settings__AppKey", syncAppKey)
        // Trust X-Forwarded-Proto, so logins work behind a proxy that ends HTTPS and calls the site over HTTP.
        .WithEnvironment("ASPNETCORE_FORWARDEDHEADERS_ENABLED", "true")
        .WithExternalHttpEndpoints()
        .WithUrlForEndpoint("https", endpoint => new() { Url = "/umbraco", DisplayText = "Backoffice" });
