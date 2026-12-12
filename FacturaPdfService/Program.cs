using FacturaPdfService.Services;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<InvoicePdfGenerator>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Autenticación entre servicios por API key (header X-Api-Key)
string apiKey = app.Configuration["ApiKey"] ?? throw new InvalidOperationException("Falta configurar ApiKey");
app.Use(async (context, next) =>
{
    if (context.Request.Path.StartsWithSegments("/swagger"))
    {
        await next();
        return;
    }
    if (!context.Request.Headers.TryGetValue("X-Api-Key", out var provided) || provided != apiKey)
    {
        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        await context.Response.WriteAsJsonAsync(new { success = false, message = "No autorizado" });
        return;
    }
    await next();
});

app.MapControllers();

app.Run();
