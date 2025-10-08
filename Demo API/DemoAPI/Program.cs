using System.Diagnostics;
using System.Text.Json.Serialization;
using System.Text.Json;

using DemoAPI.Extensions;
using DemoAPI.Internal;
using DemoAPI.Services;

using Microsoft.AspNetCore.Mvc.Controllers;

using Swashbuckle.AspNetCore.SwaggerGen;
using Asp.Versioning.ApiExplorer;

var assemblyName = typeof(Program).Assembly.GetName().Name;

var builder = WebApplication.CreateBuilder(new WebApplicationOptions
{
    Args = args,
    ContentRootPath = Directory.GetCurrentDirectory(),
});

builder.Configuration.SetBasePath(Directory.GetCurrentDirectory());

var isDevelopment = builder.Environment.IsDevelopment();

if (Debugger.IsAttached)
{
    builder.Configuration.AddJsonFile(@"appsettings.debug.json", optional: true, reloadOnChange: true);
}

builder.Configuration.AddJsonFile($@"appsettings.{builder.Environment.EnvironmentName}.json", optional: true, reloadOnChange: true)
                     .AddJsonFile($@"appsettings.{Environment.UserName}.json", optional: true, reloadOnChange: true)
                     .AddEnvironmentVariables()
                     ;

builder.Logging.AddConsole();

if (Debugger.IsAttached)
{
    builder.Logging.AddDebug();
}

builder.Services.AddSingleton(provider =>
{
    var configuration = provider.GetRequiredService<IConfiguration>();
    var connectionString = configuration.GetConnectionString(@"TableStorage");
    return new TableStorageService(connectionString!);
});

builder.Services.AddLogging(loggingBuilder => loggingBuilder.AddConsole())
                .AddProblemDetails()
                .AddRouting()
                .AddHealthChecks()
                ;

builder.Services.AddControllers(options =>
                {
                    options.SuppressAsyncSuffixInActionNames = true;
                })
                .AddJsonOptions(options =>
                {
                    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter(JsonNamingPolicy.CamelCase));
                    options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
                })
                ;

/* OpenAPI (Swagger) Configuration */

builder.Services.AddSwaggerGen(options =>
                {
                    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
                    {
                        Title = "Inventory Items API",
                        Version = "v1",
                        Description = "API to streamline inventory items management."
                    });

                    options.CustomOperationIds(apiDescription =>
                    {
                        // Ensure every single action has `operationId`, otherwise Semantic Kernel won't be able to build the plugin and its functions from the OpenAPI document (throwing a null reference exception).

                        if (apiDescription.ActionDescriptor is ControllerActionDescriptor controllerActionDescriptor)
                        {
                            return controllerActionDescriptor.ActionName;
                        }

                        if (apiDescription.TryGetMethodInfo(out var methodInfo))
                        {
                            return methodInfo.Name.RemoveAsyncSuffix();
                        }

                        return string.Empty;
                    });
                    options.OperationFilter<DefaultValuesOperationFilter>();
                    options.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, $@"{assemblyName}.xml"));
                    options.EnableAnnotations();
                    options.UseInlineDefinitionsForEnums();
                });

var app = builder.Build();

if (isDevelopment)
{
    app.UseDeveloperExceptionPage()
       .UseSwagger()
       .UseSwaggerUI(options =>
       {
           options.ConfigObject.TryItOutEnabled = isDevelopment;
           options.RoutePrefix = @"swagger";
       });
}

app.UseRouting()
   .UseExceptionHandler()
   .UseAuthentication()
   .UseAuthorization()
   .UseStatusCodePages()
   .UseEndpoints(endpoints =>
   {
       endpoints.MapControllers();
   })
   ;

try
{
    await app.RunAsync();
}
finally
{
    await app.DisposeAsync();
}
