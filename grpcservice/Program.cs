
using grpcservice.Data;
using grpcservice.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
var connStr = "DataSource=college.db;Cache=Shared";

// Add services to the container.
builder.AddServiceDefaults();

builder.Services.AddGrpc();
builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseSqlite(connStr);
});

var app = builder.Build();

// Configure the HTTP request pipeline.
app.MapGrpcService<GreeterService>();
app.MapGrpcService<StudentService>();

app.MapGet("/", () => "Communication with gRPC endpoints must be made through a gRPC client. To learn how to create a client, visit: https://go.microsoft.com/fwlink/?linkid=2086909");

app.Run();
