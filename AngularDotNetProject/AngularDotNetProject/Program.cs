using System;
using System.Threading;
using AngularDotNetProject.Repository.Repository;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace AngularDotNetProject.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var host = CreateHostBuilder(args).Build();
            ApplyMigrations(host);
            host.Run();
        }

        private static void ApplyMigrations(IHost host)
        {
            using var scope = host.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            for (var intento = 1; ; intento++)
            {
                try
                {
                    db.Database.Migrate();
                    Console.WriteLine("Migraciones aplicadas.");
                    return;
                }
                catch (Exception ex) when (intento < 20)
                {
                    Console.WriteLine($"BD no disponible (intento {intento}/20): {ex.Message}");
                    Thread.Sleep(TimeSpan.FromSeconds(5));
                }
            }
        }

        public static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)
                .ConfigureWebHostDefaults(webBuilder =>
                {
                    webBuilder.UseUrls("http://0.0.0.0:5002");
                    webBuilder.UseStartup<Startup>();
                });
    }
}