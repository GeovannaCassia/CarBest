using Estacionamento_Trabalho1_TADS.Models;
using Microsoft.EntityFrameworkCore;

namespace Estacionamento_Trabalho1_TADS
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddDbContext<ApplicationContext>(options =>
                options.UseSqlServer(@"Server=localhost\;Database=LocadoraCarBest;Trusted_Connection=True;TrustServerCertificate=True;"));

            // HABILITA CORS
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAll", policy =>
                {
                    policy.AllowAnyOrigin()
                          .AllowAnyHeader()
                          .AllowAnyMethod();
                });
            });

            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            // HABILITA CORS
            app.UseCors("AllowAll");

            // opcional — se sua API NÃO estiver rodando em HTTPS, remova isso
            // app.UseHttpsRedirection();

            app.UseAuthorization();

            app.MapControllers();

            // Criação automática do banco
            using (var scope = app.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<ApplicationContext>();
                db.Database.EnsureCreated();
            }

            app.Run();
        }
    }
}
