using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PrestaLibros.Entidades;

namespace PrestaLibros.Data.Configurations
{
    /// <summary>
    /// Configuración Fluent API para la entidad Libro.
    /// Define el mapeo a tabla, restricciones, relaciones y propiedades.
    /// </summary>
    public class LibroConfiguration : IEntityTypeConfiguration<Libro>
    {
        public void Configure(EntityTypeBuilder<Libro> builder)
        {
            // Mapeo a tabla
            builder.ToTable("Libros");

            // Clave primaria
            builder.HasKey(l => l.Id);

            // Propiedades
            builder.Property(l => l.Id)
                .ValueGeneratedOnAdd();

            builder.Property(l => l.Titulo)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(l => l.AnioPublicacion)
                .IsRequired();

            builder.Property(l => l.Disponible)
                .IsRequired()
                .HasDefaultValue(true);

            builder.Property(l => l.PrestadoA)
                .HasMaxLength(100)
                .IsRequired(false);

            builder.Property(l => l.FechaPrestamo)
                .IsRequired();

            builder.Property(l => l.Precio)
                .HasColumnType("decimal(18,2)")
                .HasDefaultValue(0);

            // Foreign Keys
            builder.Property(l => l.AutorId)
                .IsRequired();

            builder.Property(l => l.GeneroId)
                .IsRequired();

            // Relaciones
            builder.HasOne(l => l.Autor)
                .WithMany()
                .HasForeignKey(l => l.AutorId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();

            builder.HasOne(l => l.Genero)
                .WithMany()
                .HasForeignKey(l => l.GeneroId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();

            // Índices para búsquedas frecuentes
            builder.HasIndex(l => l.Titulo);
            builder.HasIndex(l => l.AutorId);
            builder.HasIndex(l => l.GeneroId);
            builder.HasIndex(l => l.Disponible);
        }
    }
}
