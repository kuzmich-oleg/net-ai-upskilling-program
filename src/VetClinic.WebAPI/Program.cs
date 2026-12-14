using System.Text.Json.Serialization;
using VetClinic.Application.Extensions;
using VetClinic.DataAccess.Extensions;
using VetClinic.Domain.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services
    .AddControllers()
    .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(
        new JsonStringEnumConverter(namingPolicy: null, allowIntegerValues: false)));

builder.Services.RegisterDomain();
builder.Services.RegisterDataAccess(builder.Configuration);
builder.Services.RegisterApplication();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "VetClinic API"));
}

app.Services.RunDbInitializer();

app.UseHttpsRedirection();

app.MapControllers();

app.Run();
