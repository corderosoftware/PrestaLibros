using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PrestaLibros.Data.Configurations;
using PrestaLibros.Entidades;

namespace PrestaLibros.Data
{
    /// <summary>
    /// DbContext principal de PrestaLibros.
    /// Gestiona todas las entidades del sistema: Autores, Géneros y Libros.
    /// Implementa Fluent API centralizado mediante clases de configuración.
    /// </summary>
    public class PrestaLibrosDbContext : IdentityDbContext<Usuario>
    {
        /// <summary>
        /// Constructor del DbContext.
        /// Recibe las opciones de configuración desde la inyección de dependencias en Program.cs
        /// </summary>
        /// <param name="options">Opciones de configuración del DbContext (conexión, provider, etc.)</param>
        public PrestaLibrosDbContext(DbContextOptions<PrestaLibrosDbContext> options)
            : base(options)
        {
        }

        /// <summary>
        /// DbSet para la entidad Autor.
        /// Permite realizar operaciones CRUD sobre la tabla Autores.
        /// </summary>
        public DbSet<Autor> Autores { get; set; }

        /// <summary>
        /// DbSet para la entidad Genero.
        /// Permite realizar operaciones CRUD sobre la tabla Generos.
        /// </summary>
        public DbSet<Genero> Generos { get; set; }

        /// <summary>
        /// DbSet para la entidad Libro.
        /// Permite realizar operaciones CRUD sobre la tabla Libros.
        /// </summary>
        public DbSet<Libro> Libros { get; set; }

        public DbSet<Prestamo> Prestamos { get; set; }

        public DbSet<CarritoItem> CarritoItems { get; set; }
        public DbSet<Orden> Ordenes { get; set; }
        public DbSet<OrdenDetalle> OrdenDetalles { get; set; }

        /// <summary>
        /// Configura el modelo de datos mediante Fluent API.
        /// Registra todas las configuraciones de entidades y aplica datos semilla.
        /// </summary>
        /// <param name="modelBuilder">Constructor del modelo para definir entidades y relaciones.</param>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Aplicar configuraciones centralizadas por entidad
            modelBuilder.ApplyConfiguration(new AutorConfiguration());
            modelBuilder.ApplyConfiguration(new GeneroConfiguration());
            modelBuilder.ApplyConfiguration(new LibroConfiguration());
            modelBuilder.ApplyConfiguration(new PrestamoConfiguration());

            modelBuilder.ApplyConfiguration(new CarritoItemConfiguration());
            modelBuilder.ApplyConfiguration(new OrdenConfiguration());
            modelBuilder.ApplyConfiguration(new OrdenDetalleConfiguration());

            /*
            modelBuilder.Entity<Usuario>(entity =>
            {
                entity.ToTable("Usuarios"); // Cambia el nombre de la tabla de Identity
            });
            */

            // Aplicar datos semilla
            SeedData(modelBuilder);
        }

        /// <summary>
        /// Inserta datos iniciales en la base de datos.
        /// Contiene los mismos datos que estaban en las listas en memoria.
        /// </summary>
        /// <param name="modelBuilder">Constructor del modelo para definir datos iniciales.</param>
        private static void SeedData(ModelBuilder modelBuilder)
        {
            // ============================================================
            // AUTORES
            // ============================================================
            modelBuilder.Entity<Autor>().HasData(
                new Autor
                {
                    Id = 1,
                    Nombre = "Gabriel",
                    Apellido = "García Márquez"
                },
                new Autor
                {
                    Id = 2,
                    Nombre = "Miguel",
                    Apellido = "de Cervantes"
                },
                new Autor
                {
                    Id = 3,
                    Nombre = "Carlos",
                    Apellido = "Ruiz Zafón"
                }
            );

            // ============================================================
            // GÉNEROS
            // ============================================================
            modelBuilder.Entity<Genero>().HasData(
                new Genero
                {
                    Id = 1,
                    Nombre = "Novela",
                    Descripcion = "Género de prosa narrativa que cuenta historias ficticias o basadas en hechos reales."
                },
                new Genero
                {
                    Id = 2,
                    Nombre = "Ciencia Ficción",
                    Descripcion = "Género literario que especula sobre futuros, tecnologías o mundos imaginarios."
                },
                new Genero
                {
                    Id = 3,
                    Nombre = "Ensayo",
                    Descripcion = "Composición escrita en prosa que trata sobre un tema de manera personal y reflexiva."
                },
                new Genero
                {
                    Id = 4,
                    Nombre = "Drama",
                    Descripcion = "Género literario destinado a ser representado en el escenario, que expresa conflictos humanos."
                },
                new Genero
                {
                    Id = 5,
                    Nombre = "Terror",
                    Descripcion = "Género que busca provocar emociones de miedo o angustia en el lector."
                }
            );

            // ============================================================
            // LIBROS
            // ============================================================
            var fechaPrestamo = new DateTime(2026, 3, 14);
            modelBuilder.Entity<Libro>().HasData(
                new Libro
                {
                    Id = 1,
                    Titulo = "Cien Años de Soledad",
                    AutorId = 1,
                    GeneroId = 1,
                    AnioPublicacion = 1967,
                    Disponible = true,
                    PrestadoA = string.Empty,
                    FechaPrestamo = fechaPrestamo,
                    Precio = 2599
                },
                new Libro
                {
                    Id = 2,
                    Titulo = "Don Quijote de la Mancha",
                    AutorId = 2,
                    GeneroId = 4,
                    AnioPublicacion = 1605,
                    Disponible = true,
                    PrestadoA = string.Empty,
                    FechaPrestamo = fechaPrestamo,
                    Precio = 1999
                },
                new Libro
                {
                    Id = 3,
                    Titulo = "La Sombra del Viento",
                    AutorId = 3,
                    GeneroId = 5,
                    AnioPublicacion = 2001,
                    Disponible = true,
                    PrestadoA = string.Empty,
                    FechaPrestamo = fechaPrestamo,
                    Precio = 2999
                }
            );
        }
    }
}
