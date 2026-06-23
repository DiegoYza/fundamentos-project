using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DarkKitchen.Datos.Migrations
{
    /// <inheritdoc />
    public partial class SiembraAdminYFanta : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // IMPORTANTE: insertar el Producto 29 ANTES de reapuntar el detalle del Pedido 10,
            // para no violar la FK DetallesPedido -> Productos.
            migrationBuilder.InsertData(
                table: "Productos",
                columns: new[] { "Id", "EstaActivo", "Nombre", "Precio" },
                values: new object[] { 29, true, "Fanta 1.5 L", 10.00m });

            migrationBuilder.InsertData(
                table: "Usuarios",
                columns: new[] { "Id", "ContrasenaPlana", "NombreUsuario", "Rol" },
                values: new object[] { 1, "admin123", "admin", "Administrador" });

            migrationBuilder.InsertData(
                table: "Recetas",
                columns: new[] { "Id", "CantidadRequerida", "IngredienteId", "ProductoId" },
                values: new object[] { 57, 1m, 15, 29 });

            migrationBuilder.UpdateData(
                table: "DetallesPedido",
                keyColumn: "Id",
                keyValue: 16,
                column: "ProductoId",
                value: 29);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Recetas",
                keyColumn: "Id",
                keyValue: 57);

            migrationBuilder.DeleteData(
                table: "Usuarios",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Productos",
                keyColumn: "Id",
                keyValue: 29);

            migrationBuilder.UpdateData(
                table: "DetallesPedido",
                keyColumn: "Id",
                keyValue: 16,
                column: "ProductoId",
                value: 20);
        }
    }
}
