using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CTPRegistroPlacas.Migrations
{
    /// <inheritdoc />
    public partial class AddFullCTPModels : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Unidad",
                table: "Stocks",
                newName: "Operador");

            migrationBuilder.RenameColumn(
                name: "TipoMaterial",
                table: "Placas",
                newName: "TipoPlaca");

            migrationBuilder.RenameColumn(
                name: "KBA",
                table: "Placas",
                newName: "Motivo");

            migrationBuilder.RenameColumn(
                name: "Curva",
                table: "Placas",
                newName: "Edicion");

            migrationBuilder.RenameColumn(
                name: "Colores",
                table: "Placas",
                newName: "Descripcion");

            migrationBuilder.RenameColumn(
                name: "Unidad",
                table: "Insumos",
                newName: "Turno");

            migrationBuilder.RenameColumn(
                name: "Punto75",
                table: "Densidades",
                newName: "Punto75_Izq");

            migrationBuilder.RenameColumn(
                name: "Punto50",
                table: "Densidades",
                newName: "Punto75_Der");

            migrationBuilder.RenameColumn(
                name: "Punto25",
                table: "Densidades",
                newName: "Punto50_Izq");

            migrationBuilder.AddColumn<DateTime>(
                name: "Fecha",
                table: "Stocks",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "Cliente",
                table: "Placas",
                type: "longtext",
                nullable: false)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "Razon",
                table: "Placas",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<bool>(
                name: "Reproceso",
                table: "Placas",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Solicitante",
                table: "Placas",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "Estado",
                table: "Incidencias",
                type: "longtext",
                nullable: false)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "Maquina",
                table: "Densidades",
                type: "longtext",
                nullable: false)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "Observaciones",
                table: "Densidades",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<decimal>(
                name: "Punto25_Der",
                table: "Densidades",
                type: "decimal(65,30)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "Punto25_Izq",
                table: "Densidades",
                type: "decimal(65,30)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "Punto50_Der",
                table: "Densidades",
                type: "decimal(65,30)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.CreateTable(
                name: "Operadores",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Nombre = table.Column<string>(type: "longtext", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Operadores", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Operadores");

            migrationBuilder.DropColumn(
                name: "Fecha",
                table: "Stocks");

            migrationBuilder.DropColumn(
                name: "Cliente",
                table: "Placas");

            migrationBuilder.DropColumn(
                name: "Razon",
                table: "Placas");

            migrationBuilder.DropColumn(
                name: "Reproceso",
                table: "Placas");

            migrationBuilder.DropColumn(
                name: "Solicitante",
                table: "Placas");

            migrationBuilder.DropColumn(
                name: "Estado",
                table: "Incidencias");

            migrationBuilder.DropColumn(
                name: "Maquina",
                table: "Densidades");

            migrationBuilder.DropColumn(
                name: "Observaciones",
                table: "Densidades");

            migrationBuilder.DropColumn(
                name: "Punto25_Der",
                table: "Densidades");

            migrationBuilder.DropColumn(
                name: "Punto25_Izq",
                table: "Densidades");

            migrationBuilder.DropColumn(
                name: "Punto50_Der",
                table: "Densidades");

            migrationBuilder.RenameColumn(
                name: "Operador",
                table: "Stocks",
                newName: "Unidad");

            migrationBuilder.RenameColumn(
                name: "TipoPlaca",
                table: "Placas",
                newName: "TipoMaterial");

            migrationBuilder.RenameColumn(
                name: "Motivo",
                table: "Placas",
                newName: "KBA");

            migrationBuilder.RenameColumn(
                name: "Edicion",
                table: "Placas",
                newName: "Curva");

            migrationBuilder.RenameColumn(
                name: "Descripcion",
                table: "Placas",
                newName: "Colores");

            migrationBuilder.RenameColumn(
                name: "Turno",
                table: "Insumos",
                newName: "Unidad");

            migrationBuilder.RenameColumn(
                name: "Punto75_Izq",
                table: "Densidades",
                newName: "Punto75");

            migrationBuilder.RenameColumn(
                name: "Punto75_Der",
                table: "Densidades",
                newName: "Punto50");

            migrationBuilder.RenameColumn(
                name: "Punto50_Izq",
                table: "Densidades",
                newName: "Punto25");
        }
    }
}
