#:package Aspire.Hosting.AppHost@17.0.1
#:package Aspire.Hosting.Dotnet@17.0.1

var builder = DistributedApplication.CreateBuilder(args);

// Three independent Umbraco sites. Ports come from each project's Properties/launchSettings.json,
// and each has its own SQLite database in its umbraco/Data folder, so no database resource is needed.
AddUmbraco("umbraco1", "uscTest/uscTest.csproj");   // https://localhost:44342
AddUmbraco("umbraco2", "uscTest2/uscTest2.csproj"); // https://localhost:44343
AddUmbraco("umbraco3", "uscTest3/uscTest3.csproj"); // https://localhost:44344

builder.Build().Run();

void AddUmbraco(string name, string projectPath) =>
    builder.AddDotnetProject(name, projectPath)
        .WithExternalHttpEndpoints()
        .WithUrlForEndpoint("https", endpoint => new() { Url = "/umbraco", DisplayText = "Backoffice" });
