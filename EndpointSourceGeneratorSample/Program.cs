using Microsoft.AspNetCore.Builder;
using Web.Api;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddGeneratedEndpoints();