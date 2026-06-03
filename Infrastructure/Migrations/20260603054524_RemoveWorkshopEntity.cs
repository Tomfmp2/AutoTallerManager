using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RemoveWorkshopEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Auditorias_Talleres_IdTaller",
                table: "Auditorias");

            migrationBuilder.DropForeignKey(
                name: "FK_Clientes_Talleres_IdTaller",
                table: "Clientes");

            migrationBuilder.DropForeignKey(
                name: "FK_Facturas_Talleres_IdTaller",
                table: "Facturas");

            migrationBuilder.DropForeignKey(
                name: "FK_OrdenesServicio_Talleres_IdTaller",
                table: "OrdenesServicio");

            migrationBuilder.DropForeignKey(
                name: "FK_Repuestos_Talleres_IdTaller",
                table: "Repuestos");

            migrationBuilder.DropForeignKey(
                name: "FK_Usuarios_Talleres_IdTaller",
                table: "Usuarios");

            migrationBuilder.DropForeignKey(
                name: "FK_Vehiculos_Talleres_IdTaller",
                table: "Vehiculos");

            migrationBuilder.DropTable(
                name: "Talleres");

            migrationBuilder.DropIndex(
                name: "IX_Vehiculos_IdTaller_Placa",
                table: "Vehiculos");

            migrationBuilder.DropIndex(
                name: "IX_Vehiculos_IdTaller_VIN",
                table: "Vehiculos");

            migrationBuilder.DropIndex(
                name: "IX_Usuarios_IdPersona",
                table: "Usuarios");

            migrationBuilder.DropIndex(
                name: "IX_Usuarios_IdTaller_IdPersona",
                table: "Usuarios");

            migrationBuilder.DropIndex(
                name: "IX_Repuestos_IdTaller_Codigo",
                table: "Repuestos");

            migrationBuilder.DropIndex(
                name: "IX_OrdenesServicio_IdTaller",
                table: "OrdenesServicio");

            migrationBuilder.DropIndex(
                name: "IX_Facturas_IdTaller_NumeroFactura",
                table: "Facturas");

            migrationBuilder.DropIndex(
                name: "IX_Clientes_IdPersona",
                table: "Clientes");

            migrationBuilder.DropIndex(
                name: "IX_Clientes_IdTaller_IdPersona",
                table: "Clientes");

            migrationBuilder.DropIndex(
                name: "IX_Auditorias_IdTaller",
                table: "Auditorias");

            migrationBuilder.DropColumn(
                name: "IdTaller",
                table: "Vehiculos");

            migrationBuilder.DropColumn(
                name: "IdTaller",
                table: "Usuarios");

            migrationBuilder.DropColumn(
                name: "IdTaller",
                table: "Repuestos");

            migrationBuilder.DropColumn(
                name: "IdTaller",
                table: "OrdenesServicio");

            migrationBuilder.DropColumn(
                name: "IdTaller",
                table: "Facturas");

            migrationBuilder.DropColumn(
                name: "IdTaller",
                table: "Clientes");

            migrationBuilder.DropColumn(
                name: "IdTaller",
                table: "Auditorias");

            migrationBuilder.CreateIndex(
                name: "IX_Vehiculos_Placa",
                table: "Vehiculos",
                column: "Placa",
                unique: true,
                filter: "\"Placa\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Vehiculos_VIN",
                table: "Vehiculos",
                column: "VIN",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Usuarios_IdPersona",
                table: "Usuarios",
                column: "IdPersona",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Repuestos_Codigo",
                table: "Repuestos",
                column: "Codigo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Clientes_IdPersona",
                table: "Clientes",
                column: "IdPersona",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Vehiculos_Placa",
                table: "Vehiculos");

            migrationBuilder.DropIndex(
                name: "IX_Vehiculos_VIN",
                table: "Vehiculos");

            migrationBuilder.DropIndex(
                name: "IX_Usuarios_IdPersona",
                table: "Usuarios");

            migrationBuilder.DropIndex(
                name: "IX_Repuestos_Codigo",
                table: "Repuestos");

            migrationBuilder.DropIndex(
                name: "IX_Clientes_IdPersona",
                table: "Clientes");

            migrationBuilder.AddColumn<int>(
                name: "IdTaller",
                table: "Vehiculos",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "IdTaller",
                table: "Usuarios",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "IdTaller",
                table: "Repuestos",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "IdTaller",
                table: "OrdenesServicio",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "IdTaller",
                table: "Facturas",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "IdTaller",
                table: "Clientes",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "IdTaller",
                table: "Auditorias",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Talleres",
                columns: table => new
                {
                    IdTaller = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Direccion = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    RazonSocial = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    Ciudad = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: true),
                    FechaCreacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Email = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Activo = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    FechaModificacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    LogoUrl = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    Nombre = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    Nit = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    Telefono = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Talleres", x => x.IdTaller);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Vehiculos_IdTaller_Placa",
                table: "Vehiculos",
                columns: new[] { "IdTaller", "Placa" },
                unique: true,
                filter: "\"Placa\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Vehiculos_IdTaller_VIN",
                table: "Vehiculos",
                columns: new[] { "IdTaller", "VIN" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Usuarios_IdPersona",
                table: "Usuarios",
                column: "IdPersona");

            migrationBuilder.CreateIndex(
                name: "IX_Usuarios_IdTaller_IdPersona",
                table: "Usuarios",
                columns: new[] { "IdTaller", "IdPersona" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Repuestos_IdTaller_Codigo",
                table: "Repuestos",
                columns: new[] { "IdTaller", "Codigo" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrdenesServicio_IdTaller",
                table: "OrdenesServicio",
                column: "IdTaller");

            migrationBuilder.CreateIndex(
                name: "IX_Facturas_IdTaller_NumeroFactura",
                table: "Facturas",
                columns: new[] { "IdTaller", "NumeroFactura" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Clientes_IdPersona",
                table: "Clientes",
                column: "IdPersona");

            migrationBuilder.CreateIndex(
                name: "IX_Clientes_IdTaller_IdPersona",
                table: "Clientes",
                columns: new[] { "IdTaller", "IdPersona" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Auditorias_IdTaller",
                table: "Auditorias",
                column: "IdTaller");

            migrationBuilder.CreateIndex(
                name: "IX_Talleres_Nit",
                table: "Talleres",
                column: "Nit",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Auditorias_Talleres_IdTaller",
                table: "Auditorias",
                column: "IdTaller",
                principalTable: "Talleres",
                principalColumn: "IdTaller",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Clientes_Talleres_IdTaller",
                table: "Clientes",
                column: "IdTaller",
                principalTable: "Talleres",
                principalColumn: "IdTaller",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Facturas_Talleres_IdTaller",
                table: "Facturas",
                column: "IdTaller",
                principalTable: "Talleres",
                principalColumn: "IdTaller",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_OrdenesServicio_Talleres_IdTaller",
                table: "OrdenesServicio",
                column: "IdTaller",
                principalTable: "Talleres",
                principalColumn: "IdTaller",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Repuestos_Talleres_IdTaller",
                table: "Repuestos",
                column: "IdTaller",
                principalTable: "Talleres",
                principalColumn: "IdTaller",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Usuarios_Talleres_IdTaller",
                table: "Usuarios",
                column: "IdTaller",
                principalTable: "Talleres",
                principalColumn: "IdTaller",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Vehiculos_Talleres_IdTaller",
                table: "Vehiculos",
                column: "IdTaller",
                principalTable: "Talleres",
                principalColumn: "IdTaller",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
