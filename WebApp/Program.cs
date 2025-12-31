using Carter;
using WebApp.Api.Configuration;

var builder = WebApplication.CreateBuilder(args);

builder.Services.ConfigureDatabase(builder.Configuration);
builder.Services.ConfigureRepository();
builder.Services.ConfigureMediator();
builder.Services.ConfigureSwagger();
builder.Services.ConfigureFluentValidation();
builder.Services.ConfigureExceptions();

builder.Services.AddCarter();
builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "WebApp API v1");
        options.RoutePrefix = "swagger";
    });
}

app.MapCarter();

app.UseExceptionHandler();
app.UseStatusCodePages();

app.Run();
