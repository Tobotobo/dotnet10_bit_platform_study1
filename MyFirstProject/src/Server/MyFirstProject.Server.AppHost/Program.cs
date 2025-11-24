using Microsoft.Extensions.Hosting;

var builder = DistributedApplication.CreateBuilder(args);

// Check out appsettings.Development.json for credentials/passwords settings.

var sqlite = builder.AddSqlite("sqlite", databaseFileName: "MyFirstProjectDb.db")
    .WithSqliteWeb(config => config.WithVolume("/var/lib/sqliteweb/MyFirstProject/data"));

var serverWebProject = builder.AddProject("serverweb", "../MyFirstProject.Server.Web/MyFirstProject.Server.Web.csproj")
    .WithExternalHttpEndpoints();

// Adding health checks endpoints to applications in non-development environments has security implications.
// See https://aka.ms/dotnet/aspire/healthchecks for details before enabling these endpoints in non-development environments.
if (builder.Environment.IsDevelopment())
{
    serverWebProject.WithHttpHealthCheck("/alive");
}


serverWebProject.WithReference(sqlite).WaitFor(sqlite);

if (builder.ExecutionContext.IsRunMode) // The following project is only added for testing purposes.
{
    // Blazor WebAssembly Standalone project.
    builder.AddProject("clientwebwasm", "../../Client/MyFirstProject.Client.Web/MyFirstProject.Client.Web.csproj")
        .WithExplicitStart();

    var mailpit = builder.AddMailPit("smtp") // For testing purposes only, in production, you would use a real SMTP server.
        .WithDataVolume("mailpit");

    serverWebProject.WithReference(mailpit);


    var tunnel = builder.AddDevTunnel("web-dev-tunnel")
        .WithAnonymousAccess()
        .WithReference(serverWebProject.WithHttpEndpoint(name: "devTunnel").GetEndpoint("devTunnel"));

    if (OperatingSystem.IsWindows())
    {
        // Blazor Hybrid Windows project.
        builder.AddProject("clientwindows", "../../Client/MyFirstProject.Client.Windows/MyFirstProject.Client.Windows.csproj")
            .WithExplicitStart();
    }

    // Blazor Hybrid MAUI project.
    var mauiapp = builder.AddMauiProject("mauiapp", @"../../Client/MyFirstProject.Client.Maui/MyFirstProject.Client.Maui.csproj");

    if (OperatingSystem.IsWindows())
    {
        mauiapp.AddWindowsDevice()
            .WithExplicitStart()
            .WithReference(serverWebProject);
    }

    if (OperatingSystem.IsMacOS())
    {
        mauiapp.AddMacCatalystDevice()
            .WithExplicitStart()
            .WithReference(serverWebProject);
    }

    if (OperatingSystem.IsMacOS())
    {
        // Windows supports iOS Simulator and Physical devices if there's a mac connected to network, but the following runners only work on macOS for now.

        mauiapp.AddiOSDevice()
            .WithExplicitStart()
            .WithOtlpDevTunnel() // Required for OpenTelemetry data collection
            .WithReference(serverWebProject, tunnel);

        mauiapp.AddiOSSimulator()
            .WithExplicitStart()
            .WithOtlpDevTunnel() // Required for OpenTelemetry data collection
            .WithReference(serverWebProject, tunnel);
    }

    mauiapp.AddAndroidDevice()
        .WithExplicitStart()
        .WithOtlpDevTunnel() // Required for OpenTelemetry data collection
        .WithReference(serverWebProject, tunnel);

    mauiapp.AddAndroidEmulator()
        .WithExplicitStart()
        .WithOtlpDevTunnel() // Required for OpenTelemetry data collection
        .WithReference(serverWebProject, tunnel);
}

await builder
    .Build()
    .RunAsync();
