using PrimeiraAPI.Infraestrutura;
using PrimeiraAPI.Model;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddTransient<IEmployeeRepository, EmployeeRepository>(); // Adiciona a implementação concreta EmployeeRepository para a interface IEmployeeRepository ao contêiner de injeção de dependência. Isso permite que o ASP.NET Core resolva as dependências corretamente quando um controlador ou outro serviço solicitar uma instância de IEmployeeRepository.
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
