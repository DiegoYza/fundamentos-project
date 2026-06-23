using DarkKitchen.Datos.Entidades;

namespace DarkKitchen.Datos.Contexto;

/// <summary>
/// Datos iniciales (semilla) del negocio real, aplicados con HasData en la migración.
/// Dark Kitchen peruana: insumos a precios de Lima, catálogo de productos y combos,
/// 15 clientes y 15 pedidos históricos de junio 2026.
///
/// NOTA: el stock de los ingredientes es el "stock inicial de almacén"; los pedidos
/// históricos NO lo descuentan retroactivamente (HasData solo inserta filas). Los
/// pedidos nuevos tomados desde la app SÍ descuentan stock (incluyendo combos).
/// </summary>
public static class SembradoInicial
{
    public static Usuario[] Usuarios() => new[]
    {
        // Usuario inicial para poder ingresar al sistema (texto plano, fines educativos).
        new Usuario { Id = 1, NombreUsuario = "admin", ContrasenaPlana = "admin123", Rol = "Administrador" },
    };

    public static Ingrediente[] Ingredientes() => new[]
    {
        new Ingrediente { Id = 1,  Nombre = "Pan Brioche Especial",            StockActual = 200m, UnidadMedida = "Unidades", CostoPorUnidad = 0.80m },
        new Ingrediente { Id = 2,  Nombre = "Carne de Res Formada (150g)",     StockActual = 180m, UnidadMedida = "Unidades", CostoPorUnidad = 2.50m },
        new Ingrediente { Id = 3,  Nombre = "Presa / Filete de Pollo Broaster",StockActual = 150m, UnidadMedida = "Unidades", CostoPorUnidad = 3.20m },
        new Ingrediente { Id = 4,  Nombre = "Papa Canchán Limpia Cortada",     StockActual = 120m, UnidadMedida = "Kg",       CostoPorUnidad = 3.00m },
        new Ingrediente { Id = 5,  Nombre = "Salchicha Clásica San Fernando",  StockActual = 250m, UnidadMedida = "Unidades", CostoPorUnidad = 0.50m },
        new Ingrediente { Id = 6,  Nombre = "Salchicha Frankfurter Suiza",     StockActual = 100m, UnidadMedida = "Unidades", CostoPorUnidad = 1.20m },
        new Ingrediente { Id = 7,  Nombre = "Chorizo Parrillero Ahumado",      StockActual = 80m,  UnidadMedida = "Unidades", CostoPorUnidad = 1.50m },
        new Ingrediente { Id = 8,  Nombre = "Tocino Ahumado en Rebanadas",     StockActual = 120m, UnidadMedida = "Unidades", CostoPorUnidad = 0.80m },
        new Ingrediente { Id = 9,  Nombre = "Queso Cheddar Láminas",           StockActual = 200m, UnidadMedida = "Unidades", CostoPorUnidad = 0.50m },
        new Ingrediente { Id = 10, Nombre = "Huevo Rosado Grande",             StockActual = 150m, UnidadMedida = "Unidades", CostoPorUnidad = 0.40m },
        new Ingrediente { Id = 11, Nombre = "Lechuga Orgánica (Picada)",       StockActual = 20m,  UnidadMedida = "Kg",       CostoPorUnidad = 3.00m },
        new Ingrediente { Id = 12, Nombre = "Tomate Italiano (Rodajas)",       StockActual = 25m,  UnidadMedida = "Kg",       CostoPorUnidad = 2.50m },
        new Ingrediente { Id = 13, Nombre = "Aceite Vegetal de Cocina",        StockActual = 40m,  UnidadMedida = "Litros",   CostoPorUnidad = 7.00m },
        new Ingrediente { Id = 14, Nombre = "Bebidas Personales (Variadas)",   StockActual = 150m, UnidadMedida = "Unidades", CostoPorUnidad = 1.50m },
        new Ingrediente { Id = 15, Nombre = "Bebidas Grandes 1.5 L (Variadas)",StockActual = 80m,  UnidadMedida = "Unidades", CostoPorUnidad = 4.50m },
    };

    public static Producto[] Productos()
    {
        (int id, string nombre, decimal precio)[] datos =
        {
            (1,  "Hamburguesa Clásica", 8.00m),
            (2,  "Hamburguesa Royal", 10.00m),
            (3,  "Hamburguesa Suprema", 12.00m),
            (4,  "Hamburguesa Broaster", 10.00m),
            (5,  "Salchipapa Clásica", 8.00m),
            (6,  "Salchipapa Royal", 10.00m),
            (7,  "Salchipapa Frankfurter", 12.00m),
            (8,  "Mega Salchipapa", 18.00m),
            (9,  "Salchibroaster", 13.00m),
            (10, "Alita Broaster", 6.00m),
            (11, "Pierna Broaster", 8.00m),
            (12, "Entrepierna Broaster", 9.00m),
            (13, "Pecho Broaster", 10.00m),
            (14, "Ensalada de Lechuga y Tomate", 4.00m),
            (15, "Agua Mineral Personal", 2.50m),
            (16, "Inca Kola Personal", 4.00m),
            (17, "Coca-Cola Personal", 4.00m),
            (18, "Fanta Personal", 4.00m),
            (19, "Inca Kola 1.5 L", 10.00m),
            (20, "Coca-Cola 1.5 L", 10.00m),
            (21, "Combo Hamburguesa Clásica + Gaseosa", 11.00m),
            (22, "Combo Hamburguesa Royal + Gaseosa", 13.00m),
            (23, "Combo Hamburguesa Suprema + Gaseosa", 15.00m),
            (24, "Combo Hamburguesa Broaster + Gaseosa", 13.00m),
            (25, "Combo Salchipapa Clásica + Gaseosa", 11.00m),
            (26, "Combo Salchipapa Royal + Gaseosa", 13.00m),
            (27, "Combo Salchipapa Frankfurter + Gaseosa", 15.00m),
            (28, "Combo Salchibroaster + Gaseosa", 16.00m),
            (29, "Fanta 1.5 L", 10.00m),
        };

        return datos
            .Select(d => new Producto { Id = d.id, Nombre = d.nombre, Precio = d.precio, EstaActivo = true })
            .ToArray();
    }

    public static Receta[] Recetas()
    {
        var lista = new List<Receta>();
        int id = 1;
        void R(int productoId, int ingredienteId, decimal cantidad) =>
            lista.Add(new Receta { Id = id++, ProductoId = productoId, IngredienteId = ingredienteId, CantidadRequerida = cantidad });

        // 1 Hamburguesa Clásica
        R(1, 1, 1); R(1, 2, 1); R(1, 4, 0.150m); R(1, 11, 0.020m); R(1, 12, 0.020m);
        // 2 Hamburguesa Royal
        R(2, 1, 1); R(2, 2, 1); R(2, 9, 1); R(2, 10, 1); R(2, 4, 0.150m);
        // 3 Hamburguesa Suprema
        R(3, 1, 1); R(3, 2, 1); R(3, 9, 1); R(3, 10, 1); R(3, 8, 1); R(3, 4, 0.150m);
        // 4 Hamburguesa Broaster
        R(4, 1, 1); R(4, 3, 1); R(4, 4, 0.150m); R(4, 11, 0.020m);
        // 5 Salchipapa Clásica
        R(5, 4, 0.250m); R(5, 5, 2);
        // 6 Salchipapa Royal
        R(6, 4, 0.250m); R(6, 5, 2); R(6, 10, 1); R(6, 9, 1);
        // 7 Salchipapa Frankfurter
        R(7, 4, 0.250m); R(7, 6, 1.5m); R(7, 7, 1); R(7, 8, 1);
        // 8 Mega Salchipapa
        R(8, 4, 0.500m); R(8, 5, 2); R(8, 6, 1.5m); R(8, 7, 1); R(8, 8, 1); R(8, 10, 1); R(8, 9, 1);
        // 9 Salchibroaster
        R(9, 4, 0.250m); R(9, 5, 1.5m); R(9, 3, 1);
        // 10 Alita Broaster
        R(10, 3, 1); R(10, 4, 0.150m);
        // 11 Pierna Broaster
        R(11, 3, 1); R(11, 4, 0.150m);
        // 12 Entrepierna Broaster
        R(12, 3, 1); R(12, 4, 0.150m);
        // 13 Pecho Broaster
        R(13, 3, 1); R(13, 4, 0.150m);
        // 14 Ensalada de Lechuga y Tomate
        R(14, 11, 0.150m); R(14, 12, 0.100m);
        // 15 Agua Mineral Personal
        R(15, 14, 1);
        // 16 Inca Kola Personal
        R(16, 14, 1);
        // 17 Coca-Cola Personal
        R(17, 14, 1);
        // 18 Fanta Personal
        R(18, 14, 1);
        // 19 Inca Kola 1.5 L
        R(19, 15, 1);
        // 20 Coca-Cola 1.5 L
        R(20, 15, 1);
        // 29 Fanta 1.5 L (agregado al final para no alterar los IDs de recetas previos)
        R(29, 15, 1);

        return lista.ToArray();
    }

    public static ComboDetalle[] Combos()
    {
        var lista = new List<ComboDetalle>();
        int id = 1;
        void C(int comboId, int componenteId, int cantidad) =>
            lista.Add(new ComboDetalle { Id = id++, ComboId = comboId, ProductoComponenteId = componenteId, Cantidad = cantidad });

        C(21, 1, 1);  C(21, 16, 1);   // Combo Hamburguesa Clásica + Gaseosa
        C(22, 2, 1);  C(22, 16, 1);   // Combo Hamburguesa Royal + Gaseosa
        C(23, 3, 1);  C(23, 17, 1);   // Combo Hamburguesa Suprema + Gaseosa
        C(24, 4, 1);  C(24, 18, 1);   // Combo Hamburguesa Broaster + Gaseosa
        C(25, 5, 1);  C(25, 16, 1);   // Combo Salchipapa Clásica + Gaseosa
        C(26, 6, 1);  C(26, 17, 1);   // Combo Salchipapa Royal + Gaseosa
        C(27, 7, 1);  C(27, 16, 1);   // Combo Salchipapa Frankfurter + Gaseosa
        C(28, 9, 1);  C(28, 16, 1);   // Combo Salchibroaster + Gaseosa

        return lista.ToArray();
    }

    public static Cliente[] Clientes() => new[]
    {
        new Cliente { Id = 1,  Telefono = "987654321", NombreCompleto = "Juan Carlos Mendoza",     Direccion = "Av. Universitaria 1420, Los Olivos" },
        new Cliente { Id = 2,  Telefono = "912345678", NombreCompleto = "María Alejandra Quispe",   Direccion = "Jr. Puno 455, Cercado de Lima" },
        new Cliente { Id = 3,  Telefono = "993882114", NombreCompleto = "Gonzalo Flores Benites",   Direccion = "Ca. Las Flores 321, San Martín de Porres" },
        new Cliente { Id = 4,  Telefono = "955612344", NombreCompleto = "Fiorella Tatiana Ramos",   Direccion = "Av. Carlos Izaguirre 890, Comas" },
        new Cliente { Id = 5,  Telefono = "934771255", NombreCompleto = "Renzo Aldair Villanueva",  Direccion = "Jr. Ancash 204, Independencia" },
        new Cliente { Id = 6,  Telefono = "972114556", NombreCompleto = "Christian Diaz Romero",    Direccion = "Av. Túpac Amaru 3411, Carabayllo" },
        new Cliente { Id = 7,  Telefono = "922883411", NombreCompleto = "Milagros Elena Palomino",  Direccion = "Ca. Tarapacá 102, Breña" },
        new Cliente { Id = 8,  Telefono = "961445223", NombreCompleto = "Kevin Alexander Castro",   Direccion = "Av. Brasil 2300, Jesús María" },
        new Cliente { Id = 9,  Telefono = "941552336", NombreCompleto = "Diana Carolina Farfán",    Direccion = "Jr. Junín 782, Rímac" },
        new Cliente { Id = 10, Telefono = "981223664", NombreCompleto = "Luis Alberto Guerrero",    Direccion = "Av. La Marina 1530, San Miguel" },
        new Cliente { Id = 11, Telefono = "913442778", NombreCompleto = "Stephanie Sofia Rojas",    Direccion = "Ca. Los Cedros 412, Lince" },
        new Cliente { Id = 12, Telefono = "994551332", NombreCompleto = "Diego Armando Paredes",    Direccion = "Jr. Huallaga 360, Cercado de Lima" },
        new Cliente { Id = 13, Telefono = "952663114", NombreCompleto = "Vanessa Brigitte Ortiz",   Direccion = "Av. Antúnez de Mayolo 650, Los Olivos" },
        new Cliente { Id = 14, Telefono = "931447885", NombreCompleto = "Bryan Smith Huamán",       Direccion = "Ca. Bolognesi 190, Independencia" },
        new Cliente { Id = 15, Telefono = "974226113", NombreCompleto = "Camila Fernanda Torres",   Direccion = "Av. Gran Chimú 840, San Juan de Lurigancho" },
    };

    public static Pedido[] Pedidos() => new[]
    {
        new Pedido { Id = 1,  ClienteId = 1,  FechaPedido = new DateTime(2026, 6, 5,  19, 30, 0), MontoTotal = 13.00m, Notas = "Con bastante tártara, sin ensalada.", Estado = "Entregado" },
        new Pedido { Id = 2,  ClienteId = 2,  FechaPedido = new DateTime(2026, 6, 8,  20, 10, 0), MontoTotal = 28.00m, Notas = "Todas las cremas, vinagreta aparte.", Estado = "Entregado" },
        new Pedido { Id = 3,  ClienteId = 3,  FechaPedido = new DateTime(2026, 6, 11, 13, 45, 0), MontoTotal = 26.50m, Notas = "Bien frito el tocino, con mayonesa.", Estado = "Entregado" },
        new Pedido { Id = 4,  ClienteId = 4,  FechaPedido = new DateTime(2026, 6, 13, 21, 5,  0), MontoTotal = 16.00m, Notas = "Con ocopa y mayonesa.", Estado = "Entregado" },
        new Pedido { Id = 5,  ClienteId = 5,  FechaPedido = new DateTime(2026, 6, 15, 14, 20, 0), MontoTotal = 18.00m, Notas = "Sin mostaza, harto ají pollero.", Estado = "Entregado" },
        new Pedido { Id = 6,  ClienteId = 6,  FechaPedido = new DateTime(2026, 6, 17, 20, 0,  0), MontoTotal = 20.00m, Notas = "Solo ketchup y mayonesa.", Estado = "Entregado" },
        new Pedido { Id = 7,  ClienteId = 7,  FechaPedido = new DateTime(2026, 6, 18, 19, 15, 0), MontoTotal = 15.00m, Notas = "Con todas las cremas y ensalada.", Estado = "Entregado" },
        new Pedido { Id = 8,  ClienteId = 8,  FechaPedido = new DateTime(2026, 6, 19, 13, 30, 0), MontoTotal = 18.00m, Notas = "Papas bien crocantes.", Estado = "Entregado" },
        new Pedido { Id = 9,  ClienteId = 9,  FechaPedido = new DateTime(2026, 6, 20, 21, 40, 0), MontoTotal = 13.00m, Notas = "Harto ají pollero.", Estado = "Entregado" },
        new Pedido { Id = 10, ClienteId = 10, FechaPedido = new DateTime(2026, 6, 21, 20, 25, 0), MontoTotal = 28.00m, Notas = "Para llevar, cubiertos y servilletas.", Estado = "Entregado" },
        new Pedido { Id = 11, ClienteId = 11, FechaPedido = new DateTime(2026, 6, 22, 19, 0,  0), MontoTotal = 13.00m, Notas = "Con tártara y vinagreta.", Estado = "Entregado" },
        new Pedido { Id = 12, ClienteId = 12, FechaPedido = new DateTime(2026, 6, 22, 21, 10, 0), MontoTotal = 34.00m, Notas = "Ensalada aparte por favor.", Estado = "Entregado" },
        new Pedido { Id = 13, ClienteId = 13, FechaPedido = new DateTime(2026, 6, 23, 12, 30, 0), MontoTotal = 15.00m, Notas = "Duplicar tártara.", Estado = "Entregado" },
        new Pedido { Id = 14, ClienteId = 14, FechaPedido = new DateTime(2026, 6, 23, 13, 15, 0), MontoTotal = 24.00m, Notas = "Sin ensalada, full cremas.", Estado = "Entregado" },
        new Pedido { Id = 15, ClienteId = 15, FechaPedido = new DateTime(2026, 6, 23, 14, 0,  0), MontoTotal = 22.00m, Notas = "Bien despachado de chorizo.", Estado = "Entregado" },
    };

    public static DetallePedido[] DetallesPedido()
    {
        var lista = new List<DetallePedido>();
        int id = 1;
        void D(int pedidoId, int productoId, int cantidad, decimal precioUnitario) =>
            lista.Add(new DetallePedido { Id = id++, PedidoId = pedidoId, ProductoId = productoId, Cantidad = cantidad, PrecioUnitario = precioUnitario });

        D(1, 22, 1, 13.00m);                                  // Combo Hamburguesa Royal + Gaseosa
        D(2, 8, 1, 18.00m);   D(2, 19, 1, 10.00m);            // Mega Salchipapa + Inca Kola 1.5 L
        D(3, 3, 2, 12.00m);   D(3, 15, 1, 2.50m);             // 2 Hamburguesa Suprema + Agua Mineral
        D(4, 28, 1, 16.00m);                                  // Combo Salchibroaster + Gaseosa
        D(5, 13, 1, 10.00m);  D(5, 1, 1, 8.00m);              // Pecho Broaster + Hamburguesa Clásica
        D(6, 5, 2, 8.00m);    D(6, 17, 1, 4.00m);             // 2 Salchipapa Clásica + Coca-Cola Personal
        D(7, 23, 1, 15.00m);                                  // Combo Hamburguesa Suprema + Gaseosa
        D(8, 7, 1, 12.00m);   D(8, 10, 1, 6.00m);             // Salchipapa Frankfurter + Alita Broaster
        D(9, 24, 1, 13.00m);                                  // Combo Hamburguesa Broaster + Gaseosa
        D(10, 8, 1, 18.00m);  D(10, 29, 1, 10.00m);           // Mega Salchipapa + Fanta 1.5 L
        D(11, 26, 1, 13.00m);                                 // Combo Salchipapa Royal + Gaseosa
        D(12, 11, 3, 8.00m);  D(12, 19, 1, 10.00m);           // 3 Pierna Broaster + Inca Kola 1.5 L
        D(13, 27, 1, 15.00m);                                 // Combo Salchipapa Frankfurter + Gaseosa
        D(14, 1, 2, 8.00m);   D(14, 16, 2, 4.00m);            // 2 Hamburguesa Clásica + 2 Inca Kola Personal
        D(15, 8, 1, 18.00m);  D(15, 14, 1, 4.00m);            // Mega Salchipapa + Ensalada

        return lista.ToArray();
    }
}
