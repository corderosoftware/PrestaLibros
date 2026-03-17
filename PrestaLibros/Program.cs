using Microsoft.EntityFrameworkCore;
using PrestaLibros.Data;
using PrestaLibros.Services.Implementaciones;
using PrestaLibros.Services.Interfaces;

namespace PrestaLibros
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            // ============================================================
            // Configurar Entity Framework Core + SQL Server
            // ============================================================
            builder.Services.AddDbContext<PrestaLibrosDbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            // ============================================================
            // Registrar servicios con inyección de dependencias
            // ============================================================
            builder.Services.AddScoped<IAutorService, AutorServiceImp>();
            builder.Services.AddScoped<IGeneroService, GeneroServiceImp>();
            builder.Services.AddScoped<ILibroService, LibroServiceImp>();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthorization();

            app.MapStaticAssets();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Libro}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
