using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PrestaLibros.Entidades;

namespace PrestaLibros.Data.Configurations
{
    /// <summary>
    /// Configuración Fluent API para la entidad Autor.
    /// Define el mapeo a tabla, restricciones, relaciones y propiedades.
    /// </summary>
    public class AutorConfiguration : IEntityTypeConfiguration<Autor>
    {
        public void Configure(EntityTypeBuilder<Autor> builder)
        {
            // Mapeo a tabla
            builder.ToTable("Autores");

            // Clave primaria
            builder.HasKey(a => a.Id);

            // Propiedades
            builder.Property(a => a.Id)
                .ValueGeneratedOnAdd();

            builder.Property(a => a.Nombre)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(a => a.Apellido)
                .IsRequired()
                .HasMaxLength(100);

            // Índice para búsquedas por nombre completo
            builder.HasIndex(a => a.Nombre);
            builder.HasIndex(a => a.Apellido);
        }
    }
}
