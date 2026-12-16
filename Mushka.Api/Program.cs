using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Mushka.Api.Extensions;
using Mushka.Api.Filters;
using Mushka.Application.Extensions;
using Mushka.Infrastructure.Database.Extensions;
using Mushka.Infrastructure.Extensions;
using Newtonsoft.Json.Serialization;
using NLog.Web;

const string CorsPolicyName = "CorsPolicy";

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseNLog();

builder.Services
    .AddApplication()
    // TODO: Rename after migration to new database
    .ConfigureNewInfrastructure(builder.Configuration.GetConnectionString("NewMushkaDb"))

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
    //options.PipelineBehaviors = [typeof(LoggingBehavior<,>)];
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
await InitializeApplication(app);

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

static async Task InitializeApplication(WebApplication app)
{
    using IServiceScope scope = app.Services.CreateScope();
    scope.MigrateDatabase();
    //await scope.LoadConfiguration();
    //await scope.LoadCentralKitchens();
    //await scope.LoadRestaurants();
    //await scope.LoadStockCatalog();
    //await scope.LoadSwiftSensorAccount();
}
