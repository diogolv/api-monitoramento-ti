using Microsoft.EntityFrameworkCore;
using MonitoramentoTiAPI.Data;


var builder = WebApplication.CreateBuilder(args);


// Configuração da Connection String
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// Configuração do DbContext para usar PostgreSQL
builder.Services.AddDbContext<ApiDbContext>(options =>
    options.UseNpgsql(connectionString));

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddControllers();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();