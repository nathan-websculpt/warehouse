var builder = DistributedApplication.CreateBuilder(args);

var api = builder
    .AddDotnetProject(
        "warehouse-api",
        "../Warehouse.Api/Warehouse.Api.csproj",
        options => options.LaunchProfileName = "https")
    .WithHttpHealthCheck(
        "/health",
        endpointName: "https");

builder
    .AddDotnetProject(
        "warehouse-web",
        "../Warehouse.Web.Blazor/Warehouse.Web.Blazor.csproj",
        options => options.LaunchProfileName = "https")
    .WithReference(api)
    .WaitFor(api)
    .WithHttpHealthCheck(
        "/health",
        endpointName: "https");

builder
    .AddDotnetProject(
        "warehouse-razor",
        "../Warehouse.Web.RazorPages/Warehouse.Web.RazorPages.csproj",
        options => options.LaunchProfileName = "https")
    .WithReference(api)
    .WaitFor(api)
    .WithHttpHealthCheck(
        "/health",
        endpointName: "https")
    .WithExplicitStart();

builder.Build().Run();