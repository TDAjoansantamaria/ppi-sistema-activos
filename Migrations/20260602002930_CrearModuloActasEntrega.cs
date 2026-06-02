using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MiProyectoMVC.Migrations
{
    /// <inheritdoc />
    public partial class CrearModuloActasEntrega : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ActasEntrega",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NumeroActa = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    UsuarioId = table.Column<int>(type: "int", nullable: false),
                    FechaActa = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ResponsableEntrega = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: true),
                    UsuarioRed = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    CorreoElectronico = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    Proceso = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: true),
                    ObservacionesGenerales = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    EstadoActa = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ActasEntrega", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ActasEntrega_Usuarios_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Aplicaciones",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Categoria = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    RequiereUsuario = table.Column<bool>(type: "bit", nullable: false),
                    RequiereCorreo = table.Column<bool>(type: "bit", nullable: false),
                    RequiereVersion = table.Column<bool>(type: "bit", nullable: false),
                    RequiereSerial = table.Column<bool>(type: "bit", nullable: false),
                    Habilitado = table.Column<bool>(type: "bit", nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Aplicaciones", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ActasEntregaActivos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ActaEntregaId = table.Column<int>(type: "int", nullable: false),
                    AsignacionActivoId = table.Column<int>(type: "int", nullable: false),
                    ActivoId = table.Column<int>(type: "int", nullable: false),
                    CodigoInterno = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    TipoActivo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Marca = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                    Modelo = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Serial = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    NombreActivo = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    Observaciones = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ActasEntregaActivos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ActasEntregaActivos_ActasEntrega_ActaEntregaId",
                        column: x => x.ActaEntregaId,
                        principalTable: "ActasEntrega",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ActasEntregaActivos_Activos_ActivoId",
                        column: x => x.ActivoId,
                        principalTable: "Activos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ActasEntregaActivos_AsignacionesActivos_AsignacionActivoId",
                        column: x => x.AsignacionActivoId,
                        principalTable: "AsignacionesActivos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ActasEntregaSoftware",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ActaEntregaId = table.Column<int>(type: "int", nullable: false),
                    AplicacionId = table.Column<int>(type: "int", nullable: false),
                    NombreAplicacion = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Categoria = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                    UsuarioAplicacion = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: true),
                    CorreoAsociado = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    Version = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    SerialLicencia = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    Observaciones = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ActasEntregaSoftware", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ActasEntregaSoftware_ActasEntrega_ActaEntregaId",
                        column: x => x.ActaEntregaId,
                        principalTable: "ActasEntrega",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ActasEntregaSoftware_Aplicaciones_AplicacionId",
                        column: x => x.AplicacionId,
                        principalTable: "Aplicaciones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Aplicaciones",
                columns: new[] { "Id", "Categoria", "FechaCreacion", "Habilitado", "Nombre", "RequiereCorreo", "RequiereSerial", "RequiereUsuario", "RequiereVersion" },
                values: new object[,]
                {
                    { 1, "SOFTWARE LICENCIADO", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "MICROSOFT OFFICE", false, true, false, true },
                    { 2, "SOFTWARE LICENCIADO", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "ANTIVIRUS", false, false, false, true },
                    { 3, "APLICACIONES CORPORATIVAS", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "SAP BUSINESS ONE", false, false, true, false },
                    { 4, "APLICACIONES CORPORATIVAS", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "CORREO ELECTRÓNICO", true, false, false, false },
                    { 5, "APLICACIONES CORPORATIVAS", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "USUARIO DE RED", false, false, true, false },
                    { 6, "APLICACIONES CORPORATIVAS", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "LABELTRAXX", false, false, true, false },
                    { 7, "SOFTWARE LIBRE AUTORIZADO", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "ADOBE READER DC", false, false, false, false },
                    { 8, "SOFTWARE LIBRE AUTORIZADO", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "FORTICLIENT VPN", false, false, true, false },
                    { 9, "SOFTWARE LIBRE AUTORIZADO", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), true, "CONEXIÓN REMOTA", false, false, false, false }
                });

            migrationBuilder.CreateIndex(
                name: "IX_ActasEntrega_UsuarioId",
                table: "ActasEntrega",
                column: "UsuarioId");

            migrationBuilder.CreateIndex(
                name: "IX_ActasEntregaActivos_ActaEntregaId",
                table: "ActasEntregaActivos",
                column: "ActaEntregaId");

            migrationBuilder.CreateIndex(
                name: "IX_ActasEntregaActivos_ActivoId",
                table: "ActasEntregaActivos",
                column: "ActivoId");

            migrationBuilder.CreateIndex(
                name: "IX_ActasEntregaActivos_AsignacionActivoId",
                table: "ActasEntregaActivos",
                column: "AsignacionActivoId");

            migrationBuilder.CreateIndex(
                name: "IX_ActasEntregaSoftware_ActaEntregaId",
                table: "ActasEntregaSoftware",
                column: "ActaEntregaId");

            migrationBuilder.CreateIndex(
                name: "IX_ActasEntregaSoftware_AplicacionId",
                table: "ActasEntregaSoftware",
                column: "AplicacionId");

            migrationBuilder.CreateIndex(
                name: "IX_Aplicaciones_Nombre",
                table: "Aplicaciones",
                column: "Nombre",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ActasEntregaActivos");

            migrationBuilder.DropTable(
                name: "ActasEntregaSoftware");

            migrationBuilder.DropTable(
                name: "ActasEntrega");

            migrationBuilder.DropTable(
                name: "Aplicaciones");
        }
    }
}
