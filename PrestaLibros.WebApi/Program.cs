
using Microsoft.EntityFrameworkCore;
using PrestaLibros.Data;
using PrestaLibros.Data.Repositories.Implementaciones;
using PrestaLibros.Data.Repositories.Interfaces;
using PrestaLibros.Services.Implementaciones;
using PrestaLibros.Services.Interfaces;

namespace PrestaLibros.WebApi
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            // Configurar DbContext
            builder.Services.AddDbContext<PrestaLibrosDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("PrestaLibrosConnection")));

            // Registrar Repositorios
            builder.Services.AddScoped<ILibroRepository, EFLibroRepository>();
            builder.Services.AddScoped<IPrestamoRepository, EFPrestamoRepository>();

            // Registrar Servicios
            builder.Services.AddScoped<ILibroService, LibroServiceImp>();
            builder.Services.AddScoped<IAutorService, AutorServiceImp>();
            builder.Services.AddScoped<IGeneroService, GeneroServiceImp>();
            builder.Services.AddScoped<IPrestamoService, PrestamoServiceImp>();

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            //builder.Services.AddOpenApi();

            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            //if (app.Environment.IsDevelopment())
            //{
            //    app.MapOpenApi();
            //}

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
