using n_layer_api.Extensions;
using n_layer_api.Middlewares;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApis(builder.Configuration);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseMiddleware<ErrorHandlingMiddleware>();

app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();