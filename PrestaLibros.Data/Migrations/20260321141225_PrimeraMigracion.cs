using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PrestaLibros.Data.Migrations
{
    /// <inheritdoc />
    public partial class PrimeraMigracion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Autores",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Apellido = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Autores", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Generos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Generos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Libros",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Titulo = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    AutorId = table.Column<int>(type: "int", nullable: false),
                    GeneroId = table.Column<int>(type: "int", nullable: false),
                    AnioPublicacion = table.Column<int>(type: "int", nullable: false),
                    Disponible = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    PrestadoA = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    FechaPrestamo = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Libros", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Libros_Autores_AutorId",
                        column: x => x.AutorId,
                        principalTable: "Autores",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Libros_Generos_GeneroId",
                        column: x => x.GeneroId,
                        principalTable: "Generos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Autores",
                columns: new[] { "Id", "Apellido", "Nombre" },
                values: new object[,]
                {
                    { 1, "García Márquez", "Gabriel" },
                    { 2, "de Cervantes", "Miguel" },
                    { 3, "Ruiz Zafón", "Carlos" }
                });

            migrationBuilder.InsertData(
                table: "Generos",
                columns: new[] { "Id", "Descripcion", "Nombre" },
                values: new object[,]
                {
                    { 1, "Género de prosa narrativa que cuenta historias ficticias o basadas en hechos reales.", "Novela" },
                    { 2, "Género literario que especula sobre futuros, tecnologías o mundos imaginarios.", "Ciencia Ficción" },
                    { 3, "Composición escrita en prosa que trata sobre un tema de manera personal y reflexiva.", "Ensayo" },
                    { 4, "Género literario destinado a ser representado en el escenario, que expresa conflictos humanos.", "Drama" },
                    { 5, "Género que busca provocar emociones de miedo o angustia en el lector.", "Terror" }
                });

            migrationBuilder.InsertData(
                table: "Libros",
                columns: new[] { "Id", "AnioPublicacion", "AutorId", "Disponible", "FechaPrestamo", "GeneroId", "PrestadoA", "Titulo" },
                values: new object[,]
                {
                    { 1, 1967, 1, true, new DateTime(2026, 3, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "", "Cien Años de Soledad" },
                    { 2, 1605, 2, true, new DateTime(2026, 3, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, "", "Don Quijote de la Mancha" },
                    { 3, 2001, 3, true, new DateTime(2026, 3, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, "", "La Sombra del Viento" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Autores_Apellido",
                table: "Autores",
                column: "Apellido");

            migrationBuilder.CreateIndex(
                name: "IX_Autores_Nombre",
                table: "Autores",
                column: "Nombre");

            migrationBuilder.CreateIndex(
                name: "IX_Generos_Nombre",
                table: "Generos",
                column: "Nombre",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Libros_AutorId",
                table: "Libros",
                column: "AutorId");

            migrationBuilder.CreateIndex(
                name: "IX_Libros_Disponible",
                table: "Libros",
                column: "Disponible");

            migrationBuilder.CreateIndex(
                name: "IX_Libros_GeneroId",
                table: "Libros",
                column: "GeneroId");

            migrationBuilder.CreateIndex(
                name: "IX_Libros_Titulo",
                table: "Libros",
                column: "Titulo");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Libros");

            migrationBuilder.DropTable(
                name: "Autores");

            migrationBuilder.DropTable(
                name: "Generos");
        }
    }
}
