using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PrestaLibros.Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace PrestaLibros.Data.Configurations;
public class PrestamoConfiguration : IEntityTypeConfiguration<Prestamo>
{
    public void Configure(EntityTypeBuilder<Prestamo> builder)
    {
        builder.ToTable("Prestamos");
        builder.HasKey(p => p.Id);

        builder.Property(p => p.FechaPrestamo).IsRequired();
        builder.Property(p => p.FechaDevolucion).IsRequired();
        builder.Property(p => p.Estado).IsRequired().HasMaxLength(20);

        builder.HasOne(p => p.Libro)
            .WithMany()
            .HasForeignKey(p => p.LibroId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(p => p.Usuario)
            .WithMany()
            .HasForeignKey(p => p.UsuarioId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
