var builder = DistributedApplication.CreateBuilder(args);

var apiService = builder.AddProject<Projects.net10_ApiService>("apiservice")
    .WithHttpHealthCheck("/health");

builder.AddProject<Projects.net10_Web>("webfrontend")
    .WithExternalHttpEndpoints()
    .WithHttpHealthCheck("/health")
    .WithReference(apiService)
    .WaitFor(apiService);

builder.Build().Run();
