using Lexlume.Common;
using Lexlume.DependencyInjection;
using Lexlume.Domain.Interfaces;
using Lexlume.Web.Api.Middlewares;
using Lexlume.Web.Api.Objects;
using Microsoft.AspNetCore.ResponseCompression;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

// Add services to the container

builder.Services.AllApplicationServices();

builder.Services.AddMemoryCache();

builder.Services.AddCors(opt =>
{
    opt.AddPolicy(Constants.CORS_ANGULAR_CLIENT_POLICY, policy =>
    {
        policy
            .WithOrigins("https://localhost:4200")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

builder.Services.AddControllers();
builder.Services.AddHttpContextAccessor();

builder.Services.AddScoped<IIdentityUser, IdentityUser>();

builder.Services.AddResponseCompression(opt =>
{
    opt.EnableForHttps = true;
    opt.Providers.Add<GzipCompressionProvider>();
});

builder.Services.Configure<GzipCompressionProviderOptions>(opt =>
{
    opt.Level = System.IO.Compression.CompressionLevel.Fastest;
});

var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseCors(Constants.CORS_ANGULAR_CLIENT_POLICY);

app.UseHttpsRedirection();
app.UseResponseCompression();

app.UseAuthentication();

app.UseMiddleware<ExceptionMiddleware>();
app.UseMiddleware<UserActivityMiddleware>();

app.UseAuthorization();

app.MapControllers();

app.Run();