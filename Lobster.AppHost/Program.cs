var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Projects.Lobster_API>("lobster-api");

builder.Build().Run();
