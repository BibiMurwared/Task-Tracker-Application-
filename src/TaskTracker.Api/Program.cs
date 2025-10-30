//FILE: Program.cs
//AUTHOR: Rodrigo Pichara Gomes
//DATE: 2025-10-10
//DESCRIPTION: Configures and runs the TaskTracker API web application.

using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using TaskTracker.Services; // ITaskRepository, InMemoryTaskRepository

var builder = WebApplication.CreateBuilder(args);

//Controllers + Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//Repository in memory
builder.Services.AddSingleton<ITaskRepository, InMemoryTaskRepository>();

//CORS
builder.Services.AddCors(opt =>
{
    opt.AddPolicy("AllowAll", p =>
        p.AllowAnyOrigin()
         .AllowAnyHeader()
         .AllowAnyMethod());
});

var app = builder.Build();

//Swagger
app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();
app.UseCors("AllowAll");

app.MapControllers();

app.Run();
