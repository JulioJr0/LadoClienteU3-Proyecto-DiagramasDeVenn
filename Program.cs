using Lado_ClienteU3_Proyecto_DiagramasDeVenn.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
//servicios
builder.Services.AddScoped<VennService>();

var app = builder.Build();

app.UseFileServer();
app.MapControllers(); //cada controlador tiene su ruta
app.Run();
