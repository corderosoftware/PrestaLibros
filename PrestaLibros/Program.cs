using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PrestaLibros.Data;
using PrestaLibros.Data.Repositories.Implementaciones;
using PrestaLibros.Data.Repositories.Interfaces;
using PrestaLibros.Entidades;
using PrestaLibros.Services.Implementaciones;
using PrestaLibros.Services.Interfaces;

namespace PrestaLibros
{
    public class Program
    {
        public static async Task Main(string[] args)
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
            // Registrar servicio de Identity
            // ============================================================
            builder.Services.AddIdentity<Usuario, IdentityRole>(options =>
            {
                options.Password.RequireDigit = true;
                options.Password.RequiredLength = 6;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequireUppercase = true;
                options.Password.RequireLowercase = true;
            })
            .AddEntityFrameworkStores<PrestaLibrosDbContext>()
            .AddDefaultTokenProviders();

            // Configurar cookies de autenticación
            builder.Services.ConfigureApplicationCookie(options =>
            {
                options.LoginPath = "/Account/Login";
                options.LogoutPath = "/Account/Logout";
                options.AccessDeniedPath = "/Account/AccessDenied";
            });


            // ============================================================
            // Registrar Repository
            // ============================================================
            builder.Services.AddScoped<ILibroRepository, EFLibroRepository>();
            builder.Services.AddScoped<IPrestamoRepository, EFPrestamoRepository>();
            builder.Services.AddScoped<ICarritoRepository, EFCarritoRepository>();
            builder.Services.AddScoped<IOrdenRepository, EFOrdenRepository>();

            // ============================================================
            // Registrar servicios con inyección de dependencias
            // ============================================================
            builder.Services.AddScoped<IAutorService, AutorServiceImp>();
            builder.Services.AddScoped<IGeneroService, GeneroServiceImp>();
            builder.Services.AddScoped<ILibroService, LibroServiceImp>();
            builder.Services.AddScoped<IPrestamoService, PrestamoServiceImp>();
            builder.Services.AddScoped<ICarritoService, CarritoServiceImp>();
            builder.Services.AddScoped<IOrdenService, OrdenServiceImp>();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            //if (!app.Environment.IsDevelopment())
            //{
            //    app.UseExceptionHandler("/Home/Error");
            //    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
            //    app.UseHsts();
            //}
            // ============================================================
            // Manejo de excepciones centralizado
            // ============================================================
            app.UseExceptionHandler("/Home/Error");

            if (!app.Environment.IsDevelopment())
            {
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapStaticAssets();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Libro}/{action=Index}/{id?}")
                .WithStaticAssets();

            await CrearRolesAsync(app);

            app.Run();
        }

        // Método para crear roles
        static async Task CrearRolesAsync(WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            string[] roles = { "Admin", "Usuario" };

            foreach (var rol in roles)
            {
                if (!await roleManager.RoleExistsAsync(rol))
                    await roleManager.CreateAsync(new IdentityRole(rol));
            }
        }
    }
}
