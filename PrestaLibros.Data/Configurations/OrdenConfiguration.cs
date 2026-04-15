using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PrestaLibros.Entidades;

namespace PrestaLibros.Data.Configurations
{
    public class OrdenConfiguration : IEntityTypeConfiguration<Orden>
    {
        public void Configure(EntityTypeBuilder<Orden> builder)
        {
            builder.ToTable("Ordenes");
            builder.HasKey(o => o.Id);

            builder.Property(o => o.Id).ValueGeneratedOnAdd();
            builder.Property(o => o.UsuarioId).IsRequired().HasMaxLength(450);
            builder.Property(o => o.FechaOrden).IsRequired();
            builder.Property(o => o.Total).IsRequired().HasColumnType("decimal(18,2)");
            builder.Property(o => o.Estado).IsRequired().HasMaxLength(50);

            builder.HasOne(o => o.Usuario)
                .WithMany()
                .HasForeignKey(o => o.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(o => o.Detalles)
                .WithOne(d => d.Orden)
                .HasForeignKey(d => d.OrdenId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(o => o.UsuarioId);
            builder.HasIndex(o => o.FechaOrden);
        }
    }
}
