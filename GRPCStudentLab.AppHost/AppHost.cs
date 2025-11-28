using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Projects;

var builder = DistributedApplication.CreateBuilder(args);

var grpc = builder.AddProject<Projects.grpcservice>("backend");

builder.AddProject<Projects.app>("frontend").WithReference(grpc);

builder.Build().Run();
