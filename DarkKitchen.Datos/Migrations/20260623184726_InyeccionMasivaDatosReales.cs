using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DarkKitchen.Datos.Migrations
{
    /// <inheritdoc />
    public partial class InyeccionMasivaDatosReales : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Clientes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Telefono = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NombreCompleto = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Direccion = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Clientes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "GastosOperativos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Descripcion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Monto = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    FechaGasto = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GastosOperativos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Ingredientes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StockActual = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    UnidadMedida = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CostoPorUnidad = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ingredientes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Productos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Precio = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    EstaActivo = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Productos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Usuarios",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NombreUsuario = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ContrasenaPlana = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Rol = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Usuarios", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Pedidos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClienteId = table.Column<int>(type: "int", nullable: false),
                    FechaPedido = table.Column<DateTime>(type: "datetime2", nullable: false),
                    MontoTotal = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    CostoDeliveryCobrado = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    PagoMotorizado = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Notas = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Estado = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pedidos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Pedidos_Clientes_ClienteId",
                        column: x => x.ClienteId,
                        principalTable: "Clientes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Mermas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IngredienteId = table.Column<int>(type: "int", nullable: false),
                    Cantidad = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    FechaMerma = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Motivo = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Mermas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Mermas_Ingredientes_IngredienteId",
                        column: x => x.IngredienteId,
                        principalTable: "Ingredientes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ComboDetalles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ComboId = table.Column<int>(type: "int", nullable: false),
                    ProductoComponenteId = table.Column<int>(type: "int", nullable: false),
                    Cantidad = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ComboDetalles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ComboDetalles_Productos_ComboId",
                        column: x => x.ComboId,
                        principalTable: "Productos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ComboDetalles_Productos_ProductoComponenteId",
                        column: x => x.ProductoComponenteId,
                        principalTable: "Productos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Recetas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductoId = table.Column<int>(type: "int", nullable: false),
                    IngredienteId = table.Column<int>(type: "int", nullable: false),
                    CantidadRequerida = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Recetas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Recetas_Ingredientes_IngredienteId",
                        column: x => x.IngredienteId,
                        principalTable: "Ingredientes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Recetas_Productos_ProductoId",
                        column: x => x.ProductoId,
                        principalTable: "Productos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DetallesPedido",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PedidoId = table.Column<int>(type: "int", nullable: false),
                    ProductoId = table.Column<int>(type: "int", nullable: false),
                    Cantidad = table.Column<int>(type: "int", nullable: false),
                    PrecioUnitario = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DetallesPedido", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DetallesPedido_Pedidos_PedidoId",
                        column: x => x.PedidoId,
                        principalTable: "Pedidos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DetallesPedido_Productos_ProductoId",
                        column: x => x.ProductoId,
                        principalTable: "Productos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Clientes",
                columns: new[] { "Id", "Direccion", "NombreCompleto", "Telefono" },
                values: new object[,]
                {
                    { 1, "Av. Universitaria 1420, Los Olivos", "Juan Carlos Mendoza", "987654321" },
                    { 2, "Jr. Puno 455, Cercado de Lima", "María Alejandra Quispe", "912345678" },
                    { 3, "Ca. Las Flores 321, San Martín de Porres", "Gonzalo Flores Benites", "993882114" },
                    { 4, "Av. Carlos Izaguirre 890, Comas", "Fiorella Tatiana Ramos", "955612344" },
                    { 5, "Jr. Ancash 204, Independencia", "Renzo Aldair Villanueva", "934771255" },
                    { 6, "Av. Túpac Amaru 3411, Carabayllo", "Christian Diaz Romero", "972114556" },
                    { 7, "Ca. Tarapacá 102, Breña", "Milagros Elena Palomino", "922883411" },
                    { 8, "Av. Brasil 2300, Jesús María", "Kevin Alexander Castro", "961445223" },
                    { 9, "Jr. Junín 782, Rímac", "Diana Carolina Farfán", "941552336" },
                    { 10, "Av. La Marina 1530, San Miguel", "Luis Alberto Guerrero", "981223664" },
                    { 11, "Ca. Los Cedros 412, Lince", "Stephanie Sofia Rojas", "913442778" },
                    { 12, "Jr. Huallaga 360, Cercado de Lima", "Diego Armando Paredes", "994551332" },
                    { 13, "Av. Antúnez de Mayolo 650, Los Olivos", "Vanessa Brigitte Ortiz", "952663114" },
                    { 14, "Ca. Bolognesi 190, Independencia", "Bryan Smith Huamán", "931447885" },
                    { 15, "Av. Gran Chimú 840, San Juan de Lurigancho", "Camila Fernanda Torres", "974226113" }
                });

            migrationBuilder.InsertData(
                table: "Ingredientes",
                columns: new[] { "Id", "CostoPorUnidad", "Nombre", "StockActual", "UnidadMedida" },
                values: new object[,]
                {
                    { 1, 0.80m, "Pan Brioche Especial", 200m, "Unidades" },
                    { 2, 2.50m, "Carne de Res Formada (150g)", 180m, "Unidades" },
                    { 3, 3.20m, "Presa / Filete de Pollo Broaster", 150m, "Unidades" },
                    { 4, 3.00m, "Papa Canchán Limpia Cortada", 120m, "Kg" },
                    { 5, 0.50m, "Salchicha Clásica San Fernando", 250m, "Unidades" },
                    { 6, 1.20m, "Salchicha Frankfurter Suiza", 100m, "Unidades" },
                    { 7, 1.50m, "Chorizo Parrillero Ahumado", 80m, "Unidades" },
                    { 8, 0.80m, "Tocino Ahumado en Rebanadas", 120m, "Unidades" },
                    { 9, 0.50m, "Queso Cheddar Láminas", 200m, "Unidades" },
                    { 10, 0.40m, "Huevo Rosado Grande", 150m, "Unidades" },
                    { 11, 3.00m, "Lechuga Orgánica (Picada)", 20m, "Kg" },
                    { 12, 2.50m, "Tomate Italiano (Rodajas)", 25m, "Kg" },
                    { 13, 7.00m, "Aceite Vegetal de Cocina", 40m, "Litros" },
                    { 14, 1.50m, "Bebidas Personales (Variadas)", 150m, "Unidades" },
                    { 15, 4.50m, "Bebidas Grandes 1.5 L (Variadas)", 80m, "Unidades" }
                });

            migrationBuilder.InsertData(
                table: "Productos",
                columns: new[] { "Id", "EstaActivo", "Nombre", "Precio" },
                values: new object[,]
                {
                    { 1, true, "Hamburguesa Clásica", 8.00m },
                    { 2, true, "Hamburguesa Royal", 10.00m },
                    { 3, true, "Hamburguesa Suprema", 12.00m },
                    { 4, true, "Hamburguesa Broaster", 10.00m },
                    { 5, true, "Salchipapa Clásica", 8.00m },
                    { 6, true, "Salchipapa Royal", 10.00m },
                    { 7, true, "Salchipapa Frankfurter", 12.00m },
                    { 8, true, "Mega Salchipapa", 18.00m },
                    { 9, true, "Salchibroaster", 13.00m },
                    { 10, true, "Alita Broaster", 6.00m },
                    { 11, true, "Pierna Broaster", 8.00m },
                    { 12, true, "Entrepierna Broaster", 9.00m },
                    { 13, true, "Pecho Broaster", 10.00m },
                    { 14, true, "Ensalada de Lechuga y Tomate", 4.00m },
                    { 15, true, "Agua Mineral Personal", 2.50m },
                    { 16, true, "Inca Kola Personal", 4.00m },
                    { 17, true, "Coca-Cola Personal", 4.00m },
                    { 18, true, "Fanta Personal", 4.00m },
                    { 19, true, "Inca Kola 1.5 L", 10.00m },
                    { 20, true, "Coca-Cola 1.5 L", 10.00m },
                    { 21, true, "Combo Hamburguesa Clásica + Gaseosa", 11.00m },
                    { 22, true, "Combo Hamburguesa Royal + Gaseosa", 13.00m },
                    { 23, true, "Combo Hamburguesa Suprema + Gaseosa", 15.00m },
                    { 24, true, "Combo Hamburguesa Broaster + Gaseosa", 13.00m },
                    { 25, true, "Combo Salchipapa Clásica + Gaseosa", 11.00m },
                    { 26, true, "Combo Salchipapa Royal + Gaseosa", 13.00m },
                    { 27, true, "Combo Salchipapa Frankfurter + Gaseosa", 15.00m },
                    { 28, true, "Combo Salchibroaster + Gaseosa", 16.00m }
                });

            migrationBuilder.InsertData(
                table: "ComboDetalles",
                columns: new[] { "Id", "Cantidad", "ComboId", "ProductoComponenteId" },
                values: new object[,]
                {
                    { 1, 1, 21, 1 },
                    { 2, 1, 21, 16 },
                    { 3, 1, 22, 2 },
                    { 4, 1, 22, 16 },
                    { 5, 1, 23, 3 },
                    { 6, 1, 23, 17 },
                    { 7, 1, 24, 4 },
                    { 8, 1, 24, 18 },
                    { 9, 1, 25, 5 },
                    { 10, 1, 25, 16 },
                    { 11, 1, 26, 6 },
                    { 12, 1, 26, 17 },
                    { 13, 1, 27, 7 },
                    { 14, 1, 27, 16 },
                    { 15, 1, 28, 9 },
                    { 16, 1, 28, 16 }
                });

            migrationBuilder.InsertData(
                table: "Pedidos",
                columns: new[] { "Id", "ClienteId", "CostoDeliveryCobrado", "Estado", "FechaPedido", "MontoTotal", "Notas", "PagoMotorizado" },
                values: new object[,]
                {
                    { 1, 1, 0m, "Entregado", new DateTime(2026, 6, 5, 19, 30, 0, 0, DateTimeKind.Unspecified), 13.00m, "Con bastante tártara, sin ensalada.", 0m },
                    { 2, 2, 0m, "Entregado", new DateTime(2026, 6, 8, 20, 10, 0, 0, DateTimeKind.Unspecified), 28.00m, "Todas las cremas, vinagreta aparte.", 0m },
                    { 3, 3, 0m, "Entregado", new DateTime(2026, 6, 11, 13, 45, 0, 0, DateTimeKind.Unspecified), 26.50m, "Bien frito el tocino, con mayonesa.", 0m },
                    { 4, 4, 0m, "Entregado", new DateTime(2026, 6, 13, 21, 5, 0, 0, DateTimeKind.Unspecified), 16.00m, "Con ocopa y mayonesa.", 0m },
                    { 5, 5, 0m, "Entregado", new DateTime(2026, 6, 15, 14, 20, 0, 0, DateTimeKind.Unspecified), 18.00m, "Sin mostaza, harto ají pollero.", 0m },
                    { 6, 6, 0m, "Entregado", new DateTime(2026, 6, 17, 20, 0, 0, 0, DateTimeKind.Unspecified), 20.00m, "Solo ketchup y mayonesa.", 0m },
                    { 7, 7, 0m, "Entregado", new DateTime(2026, 6, 18, 19, 15, 0, 0, DateTimeKind.Unspecified), 15.00m, "Con todas las cremas y ensalada.", 0m },
                    { 8, 8, 0m, "Entregado", new DateTime(2026, 6, 19, 13, 30, 0, 0, DateTimeKind.Unspecified), 18.00m, "Papas bien crocantes.", 0m },
                    { 9, 9, 0m, "Entregado", new DateTime(2026, 6, 20, 21, 40, 0, 0, DateTimeKind.Unspecified), 13.00m, "Harto ají pollero.", 0m },
                    { 10, 10, 0m, "Entregado", new DateTime(2026, 6, 21, 20, 25, 0, 0, DateTimeKind.Unspecified), 28.00m, "Para llevar, cubiertos y servilletas.", 0m },
                    { 11, 11, 0m, "Entregado", new DateTime(2026, 6, 22, 19, 0, 0, 0, DateTimeKind.Unspecified), 13.00m, "Con tártara y vinagreta.", 0m },
                    { 12, 12, 0m, "Entregado", new DateTime(2026, 6, 22, 21, 10, 0, 0, DateTimeKind.Unspecified), 34.00m, "Ensalada aparte por favor.", 0m },
                    { 13, 13, 0m, "Entregado", new DateTime(2026, 6, 23, 12, 30, 0, 0, DateTimeKind.Unspecified), 15.00m, "Duplicar tártara.", 0m },
                    { 14, 14, 0m, "Entregado", new DateTime(2026, 6, 23, 13, 15, 0, 0, DateTimeKind.Unspecified), 24.00m, "Sin ensalada, full cremas.", 0m },
                    { 15, 15, 0m, "Entregado", new DateTime(2026, 6, 23, 14, 0, 0, 0, DateTimeKind.Unspecified), 22.00m, "Bien despachado de chorizo.", 0m }
                });

            migrationBuilder.InsertData(
                table: "Recetas",
                columns: new[] { "Id", "CantidadRequerida", "IngredienteId", "ProductoId" },
                values: new object[,]
                {
                    { 1, 1m, 1, 1 },
                    { 2, 1m, 2, 1 },
                    { 3, 0.150m, 4, 1 },
                    { 4, 0.020m, 11, 1 },
                    { 5, 0.020m, 12, 1 },
                    { 6, 1m, 1, 2 },
                    { 7, 1m, 2, 2 },
                    { 8, 1m, 9, 2 },
                    { 9, 1m, 10, 2 },
                    { 10, 0.150m, 4, 2 },
                    { 11, 1m, 1, 3 },
                    { 12, 1m, 2, 3 },
                    { 13, 1m, 9, 3 },
                    { 14, 1m, 10, 3 },
                    { 15, 1m, 8, 3 },
                    { 16, 0.150m, 4, 3 },
                    { 17, 1m, 1, 4 },
                    { 18, 1m, 3, 4 },
                    { 19, 0.150m, 4, 4 },
                    { 20, 0.020m, 11, 4 },
                    { 21, 0.250m, 4, 5 },
                    { 22, 2m, 5, 5 },
                    { 23, 0.250m, 4, 6 },
                    { 24, 2m, 5, 6 },
                    { 25, 1m, 10, 6 },
                    { 26, 1m, 9, 6 },
                    { 27, 0.250m, 4, 7 },
                    { 28, 1.5m, 6, 7 },
                    { 29, 1m, 7, 7 },
                    { 30, 1m, 8, 7 },
                    { 31, 0.500m, 4, 8 },
                    { 32, 2m, 5, 8 },
                    { 33, 1.5m, 6, 8 },
                    { 34, 1m, 7, 8 },
                    { 35, 1m, 8, 8 },
                    { 36, 1m, 10, 8 },
                    { 37, 1m, 9, 8 },
                    { 38, 0.250m, 4, 9 },
                    { 39, 1.5m, 5, 9 },
                    { 40, 1m, 3, 9 },
                    { 41, 1m, 3, 10 },
                    { 42, 0.150m, 4, 10 },
                    { 43, 1m, 3, 11 },
                    { 44, 0.150m, 4, 11 },
                    { 45, 1m, 3, 12 },
                    { 46, 0.150m, 4, 12 },
                    { 47, 1m, 3, 13 },
                    { 48, 0.150m, 4, 13 },
                    { 49, 0.150m, 11, 14 },
                    { 50, 0.100m, 12, 14 },
                    { 51, 1m, 14, 15 },
                    { 52, 1m, 14, 16 },
                    { 53, 1m, 14, 17 },
                    { 54, 1m, 14, 18 },
                    { 55, 1m, 15, 19 },
                    { 56, 1m, 15, 20 }
                });

            migrationBuilder.InsertData(
                table: "DetallesPedido",
                columns: new[] { "Id", "Cantidad", "PedidoId", "PrecioUnitario", "ProductoId" },
                values: new object[,]
                {
                    { 1, 1, 1, 13.00m, 22 },
                    { 2, 1, 2, 18.00m, 8 },
                    { 3, 1, 2, 10.00m, 19 },
                    { 4, 2, 3, 12.00m, 3 },
                    { 5, 1, 3, 2.50m, 15 },
                    { 6, 1, 4, 16.00m, 28 },
                    { 7, 1, 5, 10.00m, 13 },
                    { 8, 1, 5, 8.00m, 1 },
                    { 9, 2, 6, 8.00m, 5 },
                    { 10, 1, 6, 4.00m, 17 },
                    { 11, 1, 7, 15.00m, 23 },
                    { 12, 1, 8, 12.00m, 7 },
                    { 13, 1, 8, 6.00m, 10 },
                    { 14, 1, 9, 13.00m, 24 },
                    { 15, 1, 10, 18.00m, 8 },
                    { 16, 1, 10, 10.00m, 20 },
                    { 17, 1, 11, 13.00m, 26 },
                    { 18, 3, 12, 8.00m, 11 },
                    { 19, 1, 12, 10.00m, 19 },
                    { 20, 1, 13, 15.00m, 27 },
                    { 21, 2, 14, 8.00m, 1 },
                    { 22, 2, 14, 4.00m, 16 },
                    { 23, 1, 15, 18.00m, 8 },
                    { 24, 1, 15, 4.00m, 14 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_ComboDetalles_ComboId",
                table: "ComboDetalles",
                column: "ComboId");

            migrationBuilder.CreateIndex(
                name: "IX_ComboDetalles_ProductoComponenteId",
                table: "ComboDetalles",
                column: "ProductoComponenteId");

            migrationBuilder.CreateIndex(
                name: "IX_DetallesPedido_PedidoId",
                table: "DetallesPedido",
                column: "PedidoId");

            migrationBuilder.CreateIndex(
                name: "IX_DetallesPedido_ProductoId",
                table: "DetallesPedido",
                column: "ProductoId");

            migrationBuilder.CreateIndex(
                name: "IX_Mermas_IngredienteId",
                table: "Mermas",
                column: "IngredienteId");

            migrationBuilder.CreateIndex(
                name: "IX_Pedidos_ClienteId",
                table: "Pedidos",
                column: "ClienteId");

            migrationBuilder.CreateIndex(
                name: "IX_Recetas_IngredienteId",
                table: "Recetas",
                column: "IngredienteId");

            migrationBuilder.CreateIndex(
                name: "IX_Recetas_ProductoId",
                table: "Recetas",
                column: "ProductoId");

            migrationBuilder.CreateIndex(
                name: "IX_Usuarios_NombreUsuario",
                table: "Usuarios",
                column: "NombreUsuario",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ComboDetalles");

            migrationBuilder.DropTable(
                name: "DetallesPedido");

            migrationBuilder.DropTable(
                name: "GastosOperativos");

            migrationBuilder.DropTable(
                name: "Mermas");

            migrationBuilder.DropTable(
                name: "Recetas");

            migrationBuilder.DropTable(
                name: "Usuarios");

            migrationBuilder.DropTable(
                name: "Pedidos");

            migrationBuilder.DropTable(
                name: "Ingredientes");

            migrationBuilder.DropTable(
                name: "Productos");

            migrationBuilder.DropTable(
                name: "Clientes");
        }
    }
}
