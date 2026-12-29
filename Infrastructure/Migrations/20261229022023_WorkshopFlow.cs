using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class WorkshopFlow : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Vehiculos_VIN",
                table: "Vehiculos");

            // El nombre de la categoría se guardaba en la columna "Activo" y el estado en "IsActive".
            // Se renombran para conservar los datos; el generador proponía borrarlos.
            migrationBuilder.RenameColumn(name: "Activo", table: "CategoriasRepuesto", newName: "Nombre");
            migrationBuilder.RenameColumn(name: "IsActive", table: "CategoriasRepuesto", newName: "Activo");
            migrationBuilder.RenameIndex(
                name: "IX_CategoriasRepuesto_Activo", table: "CategoriasRepuesto", newName: "IX_CategoriasRepuesto_Nombre");
            migrationBuilder.AlterColumn<string>(
                name: "Nombre", table: "CategoriasRepuesto", type: "character varying(80)", maxLength: 80, nullable: false,
                oldClrType: typeof(string), oldType: "character varying(80)", oldMaxLength: 80, oldDefaultValue: "True");
            migrationBuilder.AlterColumn<bool>(
                name: "Activo", table: "CategoriasRepuesto", type: "boolean", nullable: false, defaultValue: true,
                oldClrType: typeof(bool), oldType: "boolean");

            migrationBuilder.AlterColumn<string>(
                name: "VIN",
                table: "Vehiculos",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50);

            migrationBuilder.AddColumn<uint>(
                name: "xmin",
                table: "Repuestos",
                type: "xid",
                rowVersion: true,
                nullable: false,
                defaultValue: 0u);

            migrationBuilder.AddColumn<uint>(
                name: "xmin",
                table: "OrdenesServicio",
                type: "xid",
                rowVersion: true,
                nullable: false,
                defaultValue: 0u);

            migrationBuilder.AlterColumn<int>(
                name: "IdMetodoPago",
                table: "Facturas",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<string>(
                name: "EstadoPago",
                table: "Facturas",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50,
                oldDefaultValue: "Pendiente");

            migrationBuilder.AlterColumn<int>(
                name: "IdUsuario",
                table: "Auditorias",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.Sql("""UPDATE "Vehiculos" SET "VIN" = NULL WHERE "VIN" = '';""");

            migrationBuilder.CreateIndex(
                name: "IX_Vehiculos_VIN",
                table: "Vehiculos",
                column: "VIN",
                unique: true,
                filter: "\"VIN\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Auditorias_EntidadAfectada_IdRegistroAfectado",
                table: "Auditorias",
                columns: new[] { "EntidadAfectada", "IdRegistroAfectado" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Vehiculos_VIN",
                table: "Vehiculos");

            migrationBuilder.RenameColumn(name: "Activo", table: "CategoriasRepuesto", newName: "IsActive");
            migrationBuilder.RenameColumn(name: "Nombre", table: "CategoriasRepuesto", newName: "Activo");
            migrationBuilder.RenameIndex(
                name: "IX_CategoriasRepuesto_Nombre", table: "CategoriasRepuesto", newName: "IX_CategoriasRepuesto_Activo");
            migrationBuilder.AlterColumn<string>(
                name: "Activo", table: "CategoriasRepuesto", type: "character varying(80)", maxLength: 80, nullable: false,
                defaultValue: "True", oldClrType: typeof(string), oldType: "character varying(80)", oldMaxLength: 80);
            migrationBuilder.AlterColumn<bool>(
                name: "IsActive", table: "CategoriasRepuesto", type: "boolean", nullable: false,
                oldClrType: typeof(bool), oldType: "boolean", oldDefaultValue: true);

            migrationBuilder.DropIndex(
                name: "IX_Auditorias_EntidadAfectada_IdRegistroAfectado",
                table: "Auditorias");

            migrationBuilder.DropColumn(
                name: "xmin",
                table: "Repuestos");

            migrationBuilder.DropColumn(
                name: "xmin",
                table: "OrdenesServicio");

            migrationBuilder.AlterColumn<string>(
                name: "VIN",
                table: "Vehiculos",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "IdMetodoPago",
                table: "Facturas",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "EstadoPago",
                table: "Facturas",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "Pendiente",
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<int>(
                name: "IdUsuario",
                table: "Auditorias",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Vehiculos_VIN",
                table: "Vehiculos",
                column: "VIN",
                unique: true);
        }
    }
}
