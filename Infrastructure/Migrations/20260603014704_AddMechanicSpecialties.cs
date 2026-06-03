using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddMechanicSpecialties : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CargosMecanico",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CargosMecanico", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UsuarioCargos",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "integer", nullable: false),
                    MechanicSpecialtyId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UsuarioCargos", x => new { x.UserId, x.MechanicSpecialtyId });
                    table.ForeignKey(
                        name: "FK_UsuarioCargos_CargosMecanico_MechanicSpecialtyId",
                        column: x => x.MechanicSpecialtyId,
                        principalTable: "CargosMecanico",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_UsuarioCargos_Usuarios_UserId",
                        column: x => x.UserId,
                        principalTable: "Usuarios",
                        principalColumn: "IdUsuario",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CargosMecanico_Name",
                table: "CargosMecanico",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UsuarioCargos_MechanicSpecialtyId",
                table: "UsuarioCargos",
                column: "MechanicSpecialtyId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "UsuarioCargos");

            migrationBuilder.DropTable(
                name: "CargosMecanico");
        }
    }
}
