using EndpointSourceGeneratorSample;
using Microsoft.AspNetCore.Builder;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddGeneratedEndpoints();