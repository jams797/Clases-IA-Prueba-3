using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using ProyectoApiMvc.Bll.User;
using ProyectoApiMvc.Bll.Sale;
using ProyectoApiMvc.Services;
using ProyectoApiMvc.Filters;
using ProyectoApiMvc.Models.General;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers()
.ConfigureApiBehaviorOptions(options =>
    {
        options.InvalidModelStateResponseFactory = context =>
        {
            var errores = context.ModelState
                .Where(x => x.Value!.Errors.Count > 0)
                .Select(x => new
                {
                    Campo = x.Key,
                    Mensajes = x.Value!.Errors
                        .Select(e => e.ErrorMessage)
                        .ToList()
                }).ToList();

            var response = new ResponseGeneralModel<object>(
                false,
                errores,
                "Existen errores de validación",
                null
            );

            return new BadRequestObjectResult(response);
        };
    });
builder.Services.AddControllers(
    options => options.Filters.Add<PruebaFilter>()
);
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Seccion de Factory
builder.Services.AddScoped<IResponseGeneralFactory, ResponseGeneralFactory>();
builder.Services.AddScoped<IUserBll, UserBll>();
builder.Services.AddScoped<ISaleBll, SaleBll>();
builder.Services.AddSingleton<IInvoicePdfClient, InvoicePdfClient>();
builder.Services.AddHttpClient("InvoicePdf", client =>
{
    client.BaseAddress = new Uri(builder.Configuration["InvoicePdfService:BaseUrl"]!);
    client.DefaultRequestHeaders.Add("X-Api-Key", builder.Configuration["InvoicePdfService:ApiKey"]);
    client.Timeout = TimeSpan.FromSeconds(30);
});


builder.Services.AddHttpContextAccessor();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
