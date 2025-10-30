//FILE: Program.cs
//AUTHOR: Rodrigo Pichara Gomes
//DATE: 2025-10-10
//DESCRIPTION: Configures and runs the TaskTracker web application.

using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace TaskTracker.Web
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            var apiBaseUrl = builder.Configuration["ApiSettings:BaseUrl"];

            //Registers HttpClient
            builder.Services.AddHttpClient("TaskApi", client =>
            {
                client.BaseAddress = new Uri(apiBaseUrl!);
            });
            //Only razor pages
            builder.Services.AddRazorPages();

            var app = builder.Build();

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();
            app.UseAuthorization();

            app.MapRazorPages();
            app.Run();
        }
    }
}
