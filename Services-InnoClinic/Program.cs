using Services.InnoClinic.Extensions;
using Services.InnoClinic.Helpers;

var builder = WebApplication.CreateBuilder(args);

builder.Host.AddServiceSerilog();

builder.Services
    .AddServiceController()
    .AddServicesSwagger()
    .AddServiceRepositories()
    .AddServicesService()
    .AddServiceAuthMiddleware(builder.Configuration);

var app = builder.Build();

app.UseServiceController()
    .UseServicesSwagger()
    .UseServiceHttpsRedirect()
    .UseServiceCors()
    .UseServiceAuthMiddleware()
    .UseMiddleware<AppExceptionHandlingMiddleware>();

app.Run();
