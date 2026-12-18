using System;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Mushka.Api.Common.Extensions;
using Mushka.Api.Common.Filters;
using Mushka.Application.Extensions;
using Mushka.Infrastructure.Database.Extensions;
using Mushka.Infrastructure.Events;
using Mushka.Infrastructure.Extensions;
using Newtonsoft.Json.Serialization;
using Serilog;

const string CorsPolicyName = "CorsPolicy";

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);

    builder.Services.AddSerilog((services, configuration) => configuration
        .ReadFrom.Configuration(builder.Configuration)
        .ReadFrom.Services(services));

    builder.Services
        .AddApplication()
        .ConfigureInfrastructure(builder.Configuration.GetConnectionString("MushkaDb"))
        .AddApi();

    builder.Services
        .AddControllers()
        .AddMvcOptions(options => options.Filters.Add(typeof(ApiExceptionFilterAttribute)))
        .AddNewtonsoftJson(options =>
        {
            options.SerializerSettings.ContractResolver = new CamelCasePropertyNamesContractResolver();
            options.SerializerSettings.DateFormatString = "yyyy-MM-dd'T'HH:mm:ss'Z'";
        });

    builder.Services.AddMediator(options =>
    {
        options.ServiceLifetime = ServiceLifetime.Scoped;
        options.Namespace = "Mushka.Api.Mediator";
        options.PipelineBehaviors = [typeof(LoggingBehavior<,>)];
    });

    builder.Services.AddCors(options =>
    {
        options.AddPolicy(
            CorsPolicyName,
            policy => policy.AllowAnyOrigin()
                .AllowAnyMethod()
                .AllowAnyHeader());
    });

    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen(c => c.CustomSchemaIds(type => type.FullName?.Replace("+", ".")));

    var app = builder.Build();
    InitializeApplication(app);

    if (app.Environment.IsDevelopment())
    {
        app.UseDeveloperExceptionPage();
    }

    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Mushka API v1");
        c.RoutePrefix = string.Empty;
    });

    app.UseRouting();
    app.UseCors(CorsPolicyName);
    app.MapControllers();

    app.Run();
}
catch (Exception ex) when (ex is not HostAbortedException)
{
    Log.Fatal(ex, "Mushka API terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}

static void InitializeApplication(WebApplication app)
{
    using IServiceScope scope = app.Services.CreateScope();
    scope.MigrateDatabase();
}
