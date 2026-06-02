using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MiProyectoMVC.Migrations
{
    /// <inheritdoc />
    public partial class CrearModuloActivos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Activos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CodigoInterno = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    TipoActivo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Marca = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                    Modelo = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Serial = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    NombreActivo = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    EstadoActivo = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    FechaCompra = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Observaciones = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Procesador = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    MemoriaRam = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    DiscoDuro = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    SistemaOperativo = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    VersionOffice = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    SerialOffice = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    UsuarioAplicacion = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CorreoAsociado = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    FechaVencimientoLicencia = table.Column<DateTime>(type: "datetime2", nullable: true),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Activos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AsignacionesActivos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UsuarioId = table.Column<int>(type: "int", nullable: false),
                    ActivoId = table.Column<int>(type: "int", nullable: false),
                    FechaEntrega = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FechaDevolucion = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EstadoAsignacion = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    ResponsableEntrega = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: true),
                    ActaEntrega = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Observaciones = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AsignacionesActivos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AsignacionesActivos_Activos_ActivoId",
                        column: x => x.ActivoId,
                        principalTable: "Activos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AsignacionesActivos_Usuarios_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Activos_CodigoInterno",
                table: "Activos",
                column: "CodigoInterno",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AsignacionesActivos_ActivoId",
                table: "AsignacionesActivos",
                column: "ActivoId");

            migrationBuilder.CreateIndex(
                name: "IX_AsignacionesActivos_UsuarioId",
                table: "AsignacionesActivos",
                column: "UsuarioId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AsignacionesActivos");

            migrationBuilder.DropTable(
                name: "Activos");
        }
    }
}
