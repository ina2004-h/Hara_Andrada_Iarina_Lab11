using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Hara_Andrada_Iarina_Lab11.Data;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<Hara_Andrada_Iarina_Lab11Context>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Hara_Andrada_Iarina_Lab11Context") ?? throw new InvalidOperationException("Connection string 'Hara_Andrada_Iarina_Lab11Context' not found.")));

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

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
