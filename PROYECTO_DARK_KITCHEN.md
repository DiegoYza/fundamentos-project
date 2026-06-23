# PROYECTO DARK KITCHEN — Especificación Técnica

> **Sistema de Gestión de Escritorio (ERP) para Dark Kitchen**
> Operación por WhatsApp con delivery propio.
> Funcionalidad estrella: **Botón de Informe de Rentabilidad** (Hoy / Esta Semana / Este Mes).

---

## 0. Ficha del Proyecto

| Atributo | Valor |
|---|---|
| **Nombre de la solución** | `DarkKitchen.sln` |
| **Framework** | .NET 10 |
| **Interfaz** | Windows Forms (WinForms) — Tema Oscuro (Dark Mode) |
| **ORM** | Entity Framework Core (enfoque **Code-First**) |
| **Motor de Base de Datos** | SQL Server (mapeo lógico/conceptual en esta fase) |
| **Arquitectura** | 3 Capas físicas (3 proyectos) |
| **Seguridad** | Mínima / Texto plano (fines educativos) |
| **Idioma del código y datos** | Español (estricto) |
| **Control de versiones** | **NINGUNO** (sin Git, sin `.gitignore`, sin commits) |

> ⚠️ **Estado actual:** Esta es la fase de *planos lógicos*. No existe código real, ni base de datos, ni migraciones. Este documento debe ser **aprobado** antes de programar.

---

## 1. ARQUITECTURA DE LA SOLUCIÓN

### 1.1. Patrón general

La solución sigue una **arquitectura en 3 capas (N-Tier)** con dependencia estrictamente unidireccional. Cada capa solo conoce a la capa inmediatamente inferior. **Nunca** se salta una capa ni se invierte la dependencia.

```
┌─────────────────────────────────────────────────────────┐
│  CAPA DE PRESENTACIÓN                                     │
│  Proyecto: DarkKitchen.WinForms (Tipo: WinForms .exe)     │
│  - Formularios, controles, eventos de UI                  │
│  - NO contiene lógica de negocio ni acceso a datos        │
└───────────────────────────┬─────────────────────────────┘
                            │  (referencia / llama a)
                            ▼
┌─────────────────────────────────────────────────────────┐
│  CAPA DE NEGOCIO                                          │
│  Proyecto: DarkKitchen.Negocio (Tipo: Class Library)      │
│  - Reglas de negocio, validaciones                        │
│  - Cálculo de rentabilidad, descuento de stock            │
│  - Orquesta operaciones contra la capa de datos           │
└───────────────────────────┬─────────────────────────────┘
                            │  (referencia / llama a)
                            ▼
┌─────────────────────────────────────────────────────────┐
│  CAPA DE DATOS                                            │
│  Proyecto: DarkKitchen.Datos (Tipo: Class Library)        │
│  - DbContext (EF Core)                                    │
│  - Clases de Entidad (modelos)                            │
│  - Configuración de mapeo (Fluent API)                    │
└─────────────────────────────────────────────────────────┘
```

### 1.2. Reglas de dependencia entre proyectos

| Proyecto | Referencia a | NO puede referenciar |
|---|---|---|
| `DarkKitchen.WinForms` | `DarkKitchen.Negocio` | `DarkKitchen.Datos` (directamente) |
| `DarkKitchen.Negocio` | `DarkKitchen.Datos` | `DarkKitchen.WinForms` |
| `DarkKitchen.Datos` | *(solo paquetes EF Core)* | Las otras dos capas |

- **Flujo de llamada:** `WinForms → Negocio → Datos`.
- **Flujo de datos de retorno:** `Datos → Negocio → WinForms`.
- La capa de Presentación **nunca** instancia el `ContextoBaseDatos` directamente; siempre pasa por un servicio de la capa de Negocio.

### 1.3. Estructura de carpetas propuesta

```
sistema de gestion f/
│
├── PROYECTO_DARK_KITCHEN.md         (este documento)
├── DarkKitchen.sln
│
├── DarkKitchen.WinForms/            [CAPA DE PRESENTACIÓN]
│   ├── Formularios/
│   │   ├── FrmLogin.cs
│   │   ├── FrmRegistro.cs
│   │   ├── FrmPrincipal.cs          (Dashboard)
│   │   ├── FrmTomaPedidos.cs
│   │   ├── FrmInventario.cs
│   │   ├── FrmRegistroMerma.cs
│   │   ├── FrmGastosOperativos.cs
│   │   └── FrmInformeRentabilidad.cs
│   ├── Tema/
│   │   ├── ColoresDark.cs           (paleta de colores oscuros)
│   │   └── EstiloControles.cs       (helpers de estilo)
│   ├── Recursos/
│   └── Program.cs                   (punto de entrada)
│
├── DarkKitchen.Negocio/             [CAPA DE NEGOCIO]
│   ├── Servicios/                   (4 SERVICIOS ESPECIALIZADOS — responsabilidad única)
│   │   ├── GestorInventario.cs      ① stock, mermas, alertas de stock crítico
│   │   ├── ProcesadorPedidos.cs     ② orden WhatsApp, cliente, totales, dispara descuento
│   │   ├── AnalistaFinanciero.cs    ③ ★ fórmulas de rentabilidad (corazón del sistema)
│   │   └── CoordinadorLogistico.cs  ④ balance de delivery (cobrado vs pagado)
│   ├── DTOs/
│   │   ├── ResultadoRentabilidad.cs
│   │   ├── ResultadoDelivery.cs
│   │   ├── KpiDashboard.cs
│   │   └── AlertaStock.cs
│   └── Enums/
│       └── RangoTiempo.cs           (Hoy, EstaSemana, EsteMes)
│
└── DarkKitchen.Datos/               [CAPA DE DATOS]
    ├── Contexto/
    │   └── ContextoBaseDatos.cs     (DbContext de EF Core)
    ├── Entidades/
    │   ├── Usuario.cs
    │   ├── Producto.cs
    │   ├── Ingrediente.cs
    │   ├── Receta.cs
    │   ├── Cliente.cs
    │   ├── Pedido.cs
    │   ├── DetallePedido.cs
    │   ├── Merma.cs
    │   └── GastoOperativo.cs
    └── Configuracion/
        └── (Fluent API por entidad, opcional)
```

### 1.4. Paquetes NuGet previstos (por capa)

| Capa | Paquetes |
|---|---|
| `DarkKitchen.Datos` | `Microsoft.EntityFrameworkCore`, `Microsoft.EntityFrameworkCore.SqlServer`, `Microsoft.EntityFrameworkCore.Design` (para migraciones futuras) |
| `DarkKitchen.Negocio` | *(ninguno propio; usa EF Core vía referencia a Datos)* |
| `DarkKitchen.WinForms` | *(SDK de WinForms `net10.0-windows`)* |

---

## 2. MODELADO DE LA BASE DE DATOS (Code-First → SQL Server)

### 2.1. Diagrama de relaciones (Entidad-Relación textual)

```
Usuarios            (independiente — solo login)

Clientes 1 ───< N Pedidos 1 ───< N DetallesPedido N >─── 1 Productos
                                                                │
                                                                │ 1
                                                                ▼ N
                                                            Recetas
                                                                │ N
                                                                ▼ 1
GastosOperativos    Ingredientes 1 ───< N Mermas
(independiente)         │ 1
                        └───< N Recetas  (ya enlazado arriba)
```

Relaciones clave:
- `Pedidos` → `Clientes` (N:1)
- `DetallesPedido` → `Pedidos` (N:1) y → `Productos` (N:1)
- `Recetas` → `Productos` (N:1) y → `Ingredientes` (N:1)  → tabla puente con dato adicional `CantidadRequerida`
- `Mermas` → `Ingredientes` (N:1)
- `Usuarios` y `GastosOperativos` son tablas independientes.

### 2.2. Definición de Entidades (clases EF Core)

> Convención: nombre de tabla en plural (configurado vía `DbSet`), nombre de clase en singular. PK = `Id` (int, autoincremental `IDENTITY`). Tipos monetarios → `decimal(18,2)`.

---

#### 🧑 `Usuario` → tabla **Usuarios**

| Campo | Tipo C# | Tipo SQL Server | Restricción | Notas |
|---|---|---|---|---|
| `Id` | `int` | `INT IDENTITY` | **PK** | Autoincremental |
| `NombreUsuario` | `string` | `NVARCHAR(50)` | NOT NULL, Único | |
| `ContrasenaPlana` | `string` | `NVARCHAR(100)` | NOT NULL | ⚠️ **Texto plano, sin hash** (educativo) |
| `Rol` | `string` | `NVARCHAR(20)` | NOT NULL | Ej: "Administrador", "Empleado" |

```csharp
public class Usuario
{
    public int Id { get; set; }
    public string NombreUsuario { get; set; }
    public string ContrasenaPlana { get; set; }   // Comparación directa, sin encriptar
    public string Rol { get; set; }
}
```

---

#### 🍔 `Producto` → tabla **Productos**

| Campo | Tipo C# | Tipo SQL Server | Restricción |
|---|---|---|---|
| `Id` | `int` | `INT IDENTITY` | **PK** |
| `Nombre` | `string` | `NVARCHAR(100)` | NOT NULL |
| `Precio` | `decimal` | `DECIMAL(18,2)` | NOT NULL |
| `EstaActivo` | `bool` | `BIT` | NOT NULL, default `1` |

```csharp
public class Producto
{
    public int Id { get; set; }
    public string Nombre { get; set; }
    public decimal Precio { get; set; }
    public bool EstaActivo { get; set; }

    // Navegación
    public ICollection<Receta> Recetas { get; set; }
    public ICollection<DetallePedido> DetallesPedido { get; set; }
}
```

---

#### 🥬 `Ingrediente` → tabla **Ingredientes**

| Campo | Tipo C# | Tipo SQL Server | Restricción |
|---|---|---|---|
| `Id` | `int` | `INT IDENTITY` | **PK** |
| `Nombre` | `string` | `NVARCHAR(100)` | NOT NULL |
| `StockActual` | `decimal` | `DECIMAL(18,2)` | NOT NULL | (admite fracciones: kg, litros) |
| `UnidadMedida` | `string` | `NVARCHAR(20)` | NOT NULL | Ej: "kg", "g", "L", "ml", "unidad" |
| `CostoPorUnidad` | `decimal` | `DECIMAL(18,2)` | NOT NULL |

```csharp
public class Ingrediente
{
    public int Id { get; set; }
    public string Nombre { get; set; }
    public decimal StockActual { get; set; }
    public string UnidadMedida { get; set; }
    public decimal CostoPorUnidad { get; set; }

    // Navegación
    public ICollection<Receta> Recetas { get; set; }
    public ICollection<Merma> Mermas { get; set; }
}
```

---

#### 📋 `Receta` → tabla **Recetas** (tabla puente Producto↔Ingrediente)

| Campo | Tipo C# | Tipo SQL Server | Restricción |
|---|---|---|---|
| `Id` | `int` | `INT IDENTITY` | **PK** |
| `ProductoId` | `int` | `INT` | **FK → Productos.Id**, NOT NULL |
| `IngredienteId` | `int` | `INT` | **FK → Ingredientes.Id**, NOT NULL |
| `CantidadRequerida` | `decimal` | `DECIMAL(18,2)` | NOT NULL | Cantidad del ingrediente que consume 1 unidad del producto |

```csharp
public class Receta
{
    public int Id { get; set; }
    public int ProductoId { get; set; }
    public int IngredienteId { get; set; }
    public decimal CantidadRequerida { get; set; }

    // Navegación
    public Producto Producto { get; set; }
    public Ingrediente Ingrediente { get; set; }
}
```

---

#### 📞 `Cliente` → tabla **Clientes**

| Campo | Tipo C# | Tipo SQL Server | Restricción |
|---|---|---|---|
| `Id` | `int` | `INT IDENTITY` | **PK** |
| `Telefono` | `string` | `NVARCHAR(30)` | NOT NULL | (identificador de WhatsApp) |
| `NombreCompleto` | `string` | `NVARCHAR(150)` | NULL permitido |
| `Direccion` | `string` | `NVARCHAR(250)` | NULL permitido |

```csharp
public class Cliente
{
    public int Id { get; set; }
    public string Telefono { get; set; }
    public string NombreCompleto { get; set; }
    public string Direccion { get; set; }

    // Navegación
    public ICollection<Pedido> Pedidos { get; set; }
}
```

---

#### 🛵 `Pedido` → tabla **Pedidos**

| Campo | Tipo C# | Tipo SQL Server | Restricción |
|---|---|---|---|
| `Id` | `int` | `INT IDENTITY` | **PK** |
| `ClienteId` | `int` | `INT` | **FK → Clientes.Id**, NOT NULL |
| `FechaPedido` | `DateTime` | `DATETIME2` | NOT NULL |
| `MontoTotal` | `decimal` | `DECIMAL(18,2)` | NOT NULL | Suma de los detalles |
| `CostoDeliveryCobrado` | `decimal` | `DECIMAL(18,2)` | NOT NULL | Lo que pagó el cliente por el envío |
| `PagoMotorizado` | `decimal` | `DECIMAL(18,2)` | NOT NULL | Lo que se le paga al repartidor |

```csharp
public class Pedido
{
    public int Id { get; set; }
    public int ClienteId { get; set; }
    public DateTime FechaPedido { get; set; }
    public decimal MontoTotal { get; set; }
    public decimal CostoDeliveryCobrado { get; set; }
    public decimal PagoMotorizado { get; set; }

    // Navegación
    public Cliente Cliente { get; set; }
    public ICollection<DetallePedido> Detalles { get; set; }
}
```

---

#### 🧾 `DetallePedido` → tabla **DetallesPedido**

| Campo | Tipo C# | Tipo SQL Server | Restricción |
|---|---|---|---|
| `Id` | `int` | `INT IDENTITY` | **PK** |
| `PedidoId` | `int` | `INT` | **FK → Pedidos.Id**, NOT NULL |
| `ProductoId` | `int` | `INT` | **FK → Productos.Id**, NOT NULL |
| `Cantidad` | `int` | `INT` | NOT NULL |
| `PrecioUnitario` | `decimal` | `DECIMAL(18,2)` | NOT NULL | Precio congelado al momento de la venta |

```csharp
public class DetallePedido
{
    public int Id { get; set; }
    public int PedidoId { get; set; }
    public int ProductoId { get; set; }
    public int Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }

    // Navegación
    public Pedido Pedido { get; set; }
    public Producto Producto { get; set; }
}
```

---

#### 🗑️ `Merma` → tabla **Mermas** (pérdidas físicas registradas manualmente)

| Campo | Tipo C# | Tipo SQL Server | Restricción |
|---|---|---|---|
| `Id` | `int` | `INT IDENTITY` | **PK** |
| `IngredienteId` | `int` | `INT` | **FK → Ingredientes.Id**, NOT NULL |
| `Cantidad` | `decimal` | `DECIMAL(18,2)` | NOT NULL |
| `FechaMerma` | `DateTime` | `DATETIME2` | NOT NULL |
| `Motivo` | `string` | `NVARCHAR(250)` | NULL permitido | Ej: "Vencido", "Quemado", "Caída" |

```csharp
public class Merma
{
    public int Id { get; set; }
    public int IngredienteId { get; set; }
    public decimal Cantidad { get; set; }
    public DateTime FechaMerma { get; set; }
    public string Motivo { get; set; }

    // Navegación
    public Ingrediente Ingrediente { get; set; }
}
```

---

#### 💸 `GastoOperativo` → tabla **GastosOperativos**

| Campo | Tipo C# | Tipo SQL Server | Restricción |
|---|---|---|---|
| `Id` | `int` | `INT IDENTITY` | **PK** |
| `Descripcion` | `string` | `NVARCHAR(200)` | NOT NULL | Ej: "Luz", "Gas", "Alquiler" |
| `Monto` | `decimal` | `DECIMAL(18,2)` | NOT NULL |
| `FechaGasto` | `DateTime` | `DATETIME2` | NOT NULL |

```csharp
public class GastoOperativo
{
    public int Id { get; set; }
    public string Descripcion { get; set; }
    public decimal Monto { get; set; }
    public DateTime FechaGasto { get; set; }
}
```

### 2.3. Esquema del `ContextoBaseDatos` (DbContext)

```csharp
public class ContextoBaseDatos : DbContext
{
    public DbSet<Usuario> Usuarios { get; set; }
    public DbSet<Producto> Productos { get; set; }
    public DbSet<Ingrediente> Ingredientes { get; set; }
    public DbSet<Receta> Recetas { get; set; }
    public DbSet<Cliente> Clientes { get; set; }
    public DbSet<Pedido> Pedidos { get; set; }
    public DbSet<DetallePedido> DetallesPedido { get; set; }
    public DbSet<Merma> Mermas { get; set; }
    public DbSet<GastoOperativo> GastosOperativos { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder opciones)
    {
        // Cadena de conexión SQL Server (placeholder — fase de planos)
        opciones.UseSqlServer(
            "Server=localhost;Database=DarkKitchenDB;Trusted_Connection=True;TrustServerCertificate=True;");
    }

    protected override void OnModelCreating(ModelBuilder modelo)
    {
        // Precisión monetaria global decimal(18,2)
        // Índice único en NombreUsuario
        // Restricción de borrado (Restrict) en FKs para evitar borrados en cascada accidentales
    }
}
```

### 2.4. Restricciones de integridad recomendadas

- `Usuarios.NombreUsuario`: índice **único**.
- Todas las FK con `DeleteBehavior.Restrict` (no borrar en cascada — proteger histórico de ventas).
- Campos `decimal` → precisión `(18,2)`.
- `Producto.EstaActivo` con valor por defecto `true`.

---

## 3. FLUJOS DE LÓGICA DE NEGOCIO (Capa `DarkKitchen.Negocio`)

### 3.0. ⚖️ REGLA DE DISEÑO OBLIGATORIA — 4 Servicios Especializados

La lógica de negocio **NO** vive en una sola clase monolítica. Se divide estrictamente en **4 Servicios Especializados** independientes, cada uno con **responsabilidad única** (principio SRP). Cada servicio recibe el `ContextoBaseDatos` por su constructor (inyección simple) y solo conoce a la capa de Datos.

| # | Servicio | Responsabilidad exclusiva | Colabora con |
|---|---|---|---|
| ① | **`GestorInventario`** | Alterar el stock de `Ingredientes`, procesar **mermas manuales** y evaluar **alertas de stock crítico**. Es el **único** que toca `Ingrediente.StockActual`. | — (capa más baja de negocio) |
| ② | **`ProcesadorPedidos`** | Recibir la orden de WhatsApp, **registrar/asociar** al `Cliente`, calcular `MontoTotal` y los `DetallePedido`, y **disparar el descuento de insumos delegando** en `GestorInventario`. | → `GestorInventario` |
| ③ | **`AnalistaFinanciero`** | ★ Ejecutar **exclusivamente** las fórmulas de rentabilidad cruzando ventas, costos de recetas, mermas y gastos operativos según filtros de fecha. No modifica datos (solo lectura). | → `CoordinadorLogistico` |
| ④ | **`CoordinadorLogistico`** | Medir **exclusivamente** el balance del delivery (`CostoDeliveryCobrado` − `PagoMotorizado`) en un rango de fechas. | — (provee el dato al `AnalistaFinanciero`) |

#### Mapa de colaboración entre servicios

```
   [CAPA WinForms]
        │
        ├──────────────► ProcesadorPedidos ②
        │                      │ (delega descuento de stock)
        │                      ▼
        ├──────────────► GestorInventario ①  ◄── (mermas y alertas también
        │                                          se llaman directo desde UI)
        │
        └──────────────► AnalistaFinanciero ③
                               │ (pide el balance de delivery)
                               ▼
                         CoordinadorLogistico ④

   Todos los servicios ──────► ContextoBaseDatos (Capa de Datos)
```

#### Reglas de oro de la separación

1. **`GestorInventario` es el único dueño del stock.** Ningún otro servicio resta o suma `StockActual` por su cuenta; siempre delega en él.
2. **`ProcesadorPedidos` orquesta la venta** pero no sabe *cómo* se descuenta el stock: solo le pide a `GestorInventario` que lo haga.
3. **`AnalistaFinanciero` es de solo lectura.** Calcula, no persiste. Para la parte de delivery no duplica la fórmula: la pide a `CoordinadorLogistico`.
4. **`CoordinadorLogistico` no conoce ventas ni recetas**, solo los montos de delivery de los pedidos del rango.

#### Firma conceptual de cada servicio

```csharp
// ① GESTOR DE INVENTARIO
public class GestorInventario
{
    public GestorInventario(ContextoBaseDatos contexto) { ... }

    public void DescontarStockPorReceta(int productoId, int cantidad);   // usado por ProcesadorPedidos
    public void ValidarStockSuficiente(int productoId, int cantidad);    // pre-validación
    public Merma RegistrarMerma(int ingredienteId, decimal cantidad, string motivo);
    public List<AlertaStock> ObtenerAlertasStock(decimal umbralCritico);
}

// ② PROCESADOR DE PEDIDOS
public class ProcesadorPedidos
{
    public ProcesadorPedidos(ContextoBaseDatos contexto, GestorInventario gestorInventario) { ... }

    public Cliente RegistrarOAsociarCliente(string telefono, string nombre, string direccion);
    public Pedido ConfirmarPedido(Pedido pedido, List<DetallePedido> detalles);  // delega descuento al GestorInventario
}

// ③ ANALISTA FINANCIERO
public class AnalistaFinanciero
{
    public AnalistaFinanciero(ContextoBaseDatos contexto, CoordinadorLogistico coordinadorLogistico) { ... }

    public ResultadoRentabilidad GenerarInforme(RangoTiempo rango);   // ★ usa CoordinadorLogistico para el delivery
    public KpiDashboard ObtenerKpis(RangoTiempo rango);
}

// ④ COORDINADOR LOGÍSTICO
public class CoordinadorLogistico
{
    public CoordinadorLogistico(ContextoBaseDatos contexto) { ... }

    public ResultadoDelivery CalcularBalanceDelivery(DateTime inicio, DateTime fin);  // cobrado − pagado
}
```

> En los flujos siguientes (3.1 a 3.4) se indica qué servicio especializado ejecuta cada paso.

---

### 3.1. Flujo de Venta — Descuento automático de stock

**Servicio:** `ProcesadorPedidos.ConfirmarPedido(...)` → delega el descuento en `GestorInventario`

Cuando el operador confirma un pedido tomado por WhatsApp, ocurre lo siguiente de forma **transaccional** (todo o nada):

```
INICIO ConfirmarPedido(pedido, listaDetalles)
│
├─ 1. Abrir TRANSACCIÓN de base de datos.
│
├─ 2. Validar que cada Producto exista y esté Activo.
│
├─ 3. PRE-VALIDAR STOCK (recorrido en seco):
│     Para cada DetallePedido (Producto x Cantidad):
│         Buscar en Recetas todos los Ingredientes del Producto.
│         Para cada Receta:
│             consumo = Receta.CantidadRequerida * DetallePedido.Cantidad
│             acumular consumo por IngredienteId
│     Si algún Ingrediente.StockActual < consumoAcumulado:
│         → ABORTAR. Lanzar excepción "Stock insuficiente de {Ingrediente}".
│
├─ 4. Calcular MontoTotal = Σ (Detalle.PrecioUnitario * Detalle.Cantidad)
│     (El PrecioUnitario se congela copiándolo de Producto.Precio actual.)
│
├─ 5. Guardar el Pedido y sus DetallesPedido.
│
├─ 6. DESCONTAR STOCK real:
│     Para cada Ingrediente afectado:
│         Ingrediente.StockActual -= consumoAcumulado
│
├─ 7. Guardar cambios (SaveChanges).
│
├─ 8. COMMIT de la transacción.
│
└─ FIN → devolver Pedido confirmado.
   (Si algo falla en cualquier paso → ROLLBACK completo.)
```

**Regla clave:** el stock se descuenta leyendo la tabla `Recetas`. Un producto sin receta definida **no descuenta** ingredientes (se puede emitir una advertencia, pero no bloquea la venta).

### 3.2. Flujo de Merma Manual — Resta de stock por pérdida física

**Servicio:** `GestorInventario.RegistrarMerma(...)`

```
INICIO RegistrarMerma(ingredienteId, cantidad, motivo)
│
├─ 1. Validar cantidad > 0.
├─ 2. Buscar Ingrediente por Id. Si no existe → excepción.
├─ 3. (Opcional/configurable) Validar que cantidad <= StockActual.
│       - Modo estricto: bloquear si la merma supera el stock.
│       - Modo permisivo: permitir stock en 0 (no negativo).
├─ 4. Crear registro Merma { IngredienteId, Cantidad, FechaMerma = ahora, Motivo }.
├─ 5. Descontar: Ingrediente.StockActual -= cantidad.
├─ 6. Guardar cambios (Merma + actualización de Ingrediente) en una transacción.
└─ FIN → devolver confirmación.
```

La merma queda registrada con fecha para que el **Informe de Rentabilidad** pueda valorizarla y restarla en el rango de tiempo correspondiente.

### 3.3. ★ Algoritmo del Botón "Generar Informe de Rentabilidad"

**Servicio:** `AnalistaFinanciero.GenerarInforme(RangoTiempo rango)` — el paso 5 (Balance de Delivery) se delega en `CoordinadorLogistico.CalcularBalanceDelivery(inicio, fin)`

#### Enum de rango de tiempo

```csharp
public enum RangoTiempo { Hoy, EstaSemana, EsteMes }
```

#### Paso 0 — Determinar el rango de fechas `[fechaInicio, fechaFin]`

| Rango | fechaInicio | fechaFin |
|---|---|---|
| **Hoy** | Hoy 00:00:00 | Hoy 23:59:59 |
| **EstaSemana** | Lunes de la semana actual 00:00 | Domingo 23:59 (o "ahora") |
| **EsteMes** | Día 1 del mes 00:00 | Fin de mes 23:59 (o "ahora") |

#### Fórmula global

```
RENTABILIDAD_NETA =
      IngresosVentas
    - CostoInsumos
    - CostoMermas
    - GastosOperativos
    + BalanceDelivery

donde:
    BalanceDelivery = Σ(CostoDeliveryCobrado) - Σ(PagoMotorizado)
```

#### Paso a paso del cálculo

```
INICIO GenerarInforme(rango)
│
├─ 0. Calcular [fechaInicio, fechaFin] según el rango.
│
├─ 1. INGRESOS POR VENTAS
│     Filtrar Pedidos donde FechaPedido ∈ [inicio, fin].
│     IngresosVentas = Σ Pedido.MontoTotal
│        (= Σ de DetallePedido.PrecioUnitario * Cantidad)
│
├─ 2. COSTO DE INSUMOS (costo de la mercadería vendida — CMV)
│     Para cada Pedido del rango:
│         Para cada DetallePedido:
│             Buscar Recetas del Producto.
│             Para cada Receta:
│                 costo = Receta.CantidadRequerida
│                         * Ingrediente.CostoPorUnidad
│                         * DetallePedido.Cantidad
│                 acumular en CostoInsumos
│
├─ 3. COSTO DE MERMAS
│     Filtrar Mermas donde FechaMerma ∈ [inicio, fin].
│     Para cada Merma:
│         costo = Merma.Cantidad * Ingrediente.CostoPorUnidad
│         acumular en CostoMermas
│
├─ 4. GASTOS OPERATIVOS
│     Filtrar GastosOperativos donde FechaGasto ∈ [inicio, fin].
│     GastosOperativos = Σ Gasto.Monto
│
├─ 5. BALANCE DE DELIVERY
│     Sobre los Pedidos del rango:
│         totalCobrado  = Σ Pedido.CostoDeliveryCobrado
│         totalPagado   = Σ Pedido.PagoMotorizado
│         BalanceDelivery = totalCobrado - totalPagado
│         (positivo = el delivery deja ganancia; negativo = es subsidiado)
│
├─ 6. RENTABILIDAD NETA
│     RentabilidadNeta = IngresosVentas
│                      - CostoInsumos
│                      - CostoMermas
│                      - GastosOperativos
│                      + BalanceDelivery
│
├─ 7. MÉTRICAS DERIVADAS (opcionales para el dashboard)
│     MargenBruto   = IngresosVentas - CostoInsumos
│     MargenPorc    = (RentabilidadNeta / IngresosVentas) * 100   (si Ingresos > 0)
│     TicketPromedio= IngresosVentas / CantidadPedidos
│
└─ FIN → devolver objeto ResultadoRentabilidad con todos los valores.
```

#### DTO de salida

```csharp
public class ResultadoRentabilidad
{
    public RangoTiempo Rango { get; set; }
    public DateTime FechaInicio { get; set; }
    public DateTime FechaFin { get; set; }

    public decimal IngresosVentas { get; set; }
    public decimal CostoInsumos { get; set; }
    public decimal CostoMermas { get; set; }
    public decimal GastosOperativos { get; set; }
    public decimal BalanceDelivery { get; set; }

    public decimal RentabilidadNeta { get; set; }   // resultado final
    public decimal MargenBruto { get; set; }
    public decimal MargenPorcentaje { get; set; }
    public int CantidadPedidos { get; set; }
    public decimal TicketPromedio { get; set; }
}
```

#### Ejemplo numérico (rango: "Hoy")

| Concepto | Cálculo | Valor |
|---|---|---|
| Ingresos por ventas | 20 pedidos | **+ S/ 200.000** |
| Costo de insumos (CMV) | recetas valorizadas | − S/ 70.000 |
| Costo de mermas | 1 caja de tomates vencida | − S/ 5.000 |
| Gastos operativos | gas + luz prorrateados | − S/ 15.000 |
| Delivery cobrado | Σ S/ 30.000 | (cobrado) |
| Pago a motorizados | Σ S/ 25.000 | (pagado) |
| **Balance delivery** | 30.000 − 25.000 | **+ S/ 5.000** |
| **RENTABILIDAD NETA** | 200.000 − 70.000 − 5.000 − 15.000 + 5.000 | **= S/ 115.000** |

### 3.4. Cálculo de KPIs y Alertas de Stock (para el Dashboard)

**Servicios:** `AnalistaFinanciero.ObtenerKpis(rango)` (KPIs financieros) y `GestorInventario.ObtenerAlertasStock(decimal umbral)` (stock crítico)

```
- KPI Ventas de Hoy        → ServicioRentabilidad (rango Hoy).IngresosVentas
- KPI Rentabilidad de Hoy  → ServicioRentabilidad (rango Hoy).RentabilidadNeta
- KPI Pedidos de Hoy       → conteo de Pedidos del día
- Alertas de Stock Crítico:
      Recorrer Ingredientes donde StockActual <= UmbralCritico
      → devolver lista AlertaStock { Nombre, StockActual, UnidadMedida }
      → en UI se pintan en color rojo/naranja.
```

---

## 4. DISEÑO DE INTERFAZ DE USUARIO (Wireframes en texto)

### 4.0. Paleta de Tema Oscuro (Dark Mode)

| Elemento | Color (hex) | Uso |
|---|---|---|
| Fondo principal | `#1E1E2E` | Fondo de formularios |
| Fondo de paneles | `#27293D` | Tarjetas / cajas |
| Acento primario | `#7B61FF` (violeta) | Botones principales |
| Acento positivo | `#4CAF50` (verde) | Ganancias / OK |
| Acento negativo | `#FF5252` (rojo) | Pérdidas / alertas |
| Acento advertencia | `#FFB74D` (naranja) | Stock bajo |
| Texto principal | `#EAEAEA` | Texto |
| Texto secundario | `#9A9A9A` | Etiquetas tenues |

---

### 4.1. Mockup — Login / Registro (`FrmLogin` / `FrmRegistro`)

```
┌──────────────────────────────────────────────────┐
│  ███  DARK KITCHEN ERP                        ─ ☐ ✕│
│ (fondo #1E1E2E)                                    │
│                                                    │
│                  🍔  DARK KITCHEN                   │
│              Sistema de Gestión Integral           │
│                                                    │
│        ┌──────────────────────────────────┐       │
│        │  Usuario                          │       │
│        │  [_______________________]        │       │
│        │                                   │       │
│        │  Contraseña                       │       │
│        │  [_______________________]        │       │
│        │                                   │       │
│        │   [  INICIAR SESIÓN  ]  (violeta) │       │
│        │                                   │       │
│        │   ¿No tienes cuenta? Registrarse  │       │
│        └──────────────────────────────────┘       │
│                                                    │
│   Nota: validación de texto plano contra Usuarios  │
└──────────────────────────────────────────────────┘

   ── Registro (FrmRegistro) ──
   ┌──────────────────────────────────┐
   │  Nombre de usuario [__________]   │
   │  Contraseña        [__________]   │
   │  Rol               [▼ Empleado ]  │   (Administrador / Empleado)
   │       [  CREAR CUENTA  ]          │
   └──────────────────────────────────┘
```

- **Login:** `ServicioUsuarios.ValidarLogin(usuario, contrasena)` → compara `ContrasenaPlana` con `==` (sin hash).
- **Registro:** inserta fila en `Usuarios` con la contraseña en texto plano.

---

### 4.2. Mockup — Panel Principal / Dashboard (`FrmPrincipal`)

```
┌───────────────────────────────────────────────────────────────────────┐
│  DARK KITCHEN ERP        Usuario: admin (Administrador)          ─ ☐ ✕  │
├──────────────┬────────────────────────────────────────────────────────┤
│  MENÚ         │   DASHBOARD                                             │
│  (lateral)    │                                                         │
│  ▸ Dashboard  │   ┌─ Rango: ( • Hoy ) ( Semana ) ( Mes ) ──────────┐   │
│  ▸ Pedidos    │   │                                                  │   │
│  ▸ Inventario │   │   ╔══════════════════════════════════════════╗  │   │
│  ▸ Mermas     │   │   ║   📊  GENERAR INFORME DE RENTABILIDAD     ║  │   │
│  ▸ Gastos     │   │   ║         (botón grande, violeta)          ║  │   │
│  ▸ Productos  │   │   ╚══════════════════════════════════════════╝  │   │
│  ▸ Clientes   │   └──────────────────────────────────────────────────┘ │
│               │                                                         │
│  ──────────   │   ┌── KPIs FINANCIEROS (Hoy) ──────────────────────┐   │
│  [ Salir ]    │   │  ┌──────────┐ ┌──────────┐ ┌──────────────┐    │   │
│               │   │  │ VENTAS   │ │ PEDIDOS  │ │ RENTABILIDAD  │    │   │
│               │   │  │ S/ 200.000 │ │   20     │ │  S/ 115.000 🟢  │    │   │
│               │   │  └──────────┘ └──────────┘ └──────────────┘    │   │
│               │   └────────────────────────────────────────────────┘   │
│               │                                                         │
│               │   ┌── ⚠ ALERTAS DE STOCK CRÍTICO ─────────────────┐    │
│               │   │  🔴 Tomate         0.5 kg   (mínimo 2 kg)      │    │
│               │   │  🟠 Pan de hamb.    8 u      (mínimo 20 u)     │    │
│               │   │  🟠 Queso cheddar   1.2 kg   (mínimo 3 kg)     │    │
│               │   └────────────────────────────────────────────────┘   │
└──────────────┴────────────────────────────────────────────────────────┘
```

- El selector de rango (Hoy/Semana/Mes) alimenta tanto el botón de informe como los KPIs.
- KPI Rentabilidad: verde si ≥ 0, rojo si < 0.

---

### 4.3. Mockup — Toma de Pedidos por WhatsApp (`FrmTomaPedidos`)

```
┌───────────────────────────────────────────────────────────────────────┐
│  NUEVO PEDIDO (WhatsApp)                                         ─ ☐ ✕  │
├───────────────────────────────────────────────────────────────────────┤
│  CLIENTE                                                                │
│   Teléfono [ +54 9 11 ____ ____ ]  [🔍 Buscar]   (autocompleta si existe)│
│   Nombre   [______________________]                                     │
│   Dirección[______________________________________________]            │
│                                                                         │
├───────────────────────────────────────────────────────────────────────┤
│  PRODUCTOS                                                              │
│   Producto [▼ Hamburguesa Clásica ]  Cant [ 2 ]   [ + Agregar ]         │
│   ┌──────────────────────────────┬──────┬───────────┬──────────┐       │
│   │ Producto                     │ Cant │ P. Unit.  │ Subtotal │       │
│   ├──────────────────────────────┼──────┼───────────┼──────────┤       │
│   │ Hamburguesa Clásica          │  2   │ S/ 5.000  │ S/ 10.000│       │
│   │ Papas Cheddar                │  1   │ S/ 3.500  │ S/ 3.500 │       │
│   └──────────────────────────────┴──────┴───────────┴──────────┘       │
│                                                                         │
├───────────────────────────────────────────────────────────────────────┤
│  DELIVERY                                                              │
│   Costo delivery cobrado [ S/ 1.500 ]   Pago al motorizado [ S/ 1.200 ] │
│                                                                         │
│   ────────────────────────────────────  TOTAL PEDIDO:  S/ 15.000        │
│                                                                         │
│        [  CONFIRMAR PEDIDO  ] (violeta)      [ Cancelar ]               │
│                                                                         │
│   * Al confirmar: se descuenta stock según Recetas (transacción).      │
└───────────────────────────────────────────────────────────────────────┘
```

- "Buscar" por teléfono → si el cliente existe, autocompleta nombre y dirección; si no, lo crea.
- "Confirmar Pedido" dispara `ServicioPedidos.ConfirmarPedido` (sección 3.1).

---

### 4.4. Mockup — Inventario y Registro de Mermas (`FrmInventario` / `FrmRegistroMerma`)

```
┌───────────────────────────────────────────────────────────────────────┐
│  GESTIÓN DE INVENTARIO                                           ─ ☐ ✕  │
├───────────────────────────────────────────────────────────────────────┤
│  INGREDIENTES                                  [ + Nuevo Ingrediente ]  │
│   ┌────────────────┬───────────┬────────┬──────────────┬────────────┐  │
│   │ Ingrediente    │ Stock     │ Unidad │ Costo/Unidad │ Estado     │  │
│   ├────────────────┼───────────┼────────┼──────────────┼────────────┤  │
│   │ Carne molida   │   12.0    │  kg    │   S/ 4.500   │  🟢 OK     │  │
│   │ Tomate         │    0.5    │  kg    │   S/ 1.200   │  🔴 BAJO   │  │
│   │ Pan hamburguesa│    8      │  u     │   S/ 300     │  🟠 BAJO   │  │
│   │ Queso cheddar  │    1.2    │  kg    │   S/ 6.000   │  🟠 BAJO   │  │
│   └────────────────┴───────────┴────────┴──────────────┴────────────┘  │
│                                                                         │
│        [ ✏ Editar ]   [ 🗑 Registrar Merma ]                            │
└───────────────────────────────────────────────────────────────────────┘

   ── Registrar Merma Manual (FrmRegistroMerma) ──
   ┌──────────────────────────────────────────────┐
   │  Ingrediente   [▼ Tomate                  ]   │
   │  Stock actual:  0.5 kg                        │
   │  Cantidad de merma [ 0.3 ]  kg                │
   │  Motivo        [ Producto vencido         ]   │
   │  Fecha         [ 23/06/2026 ] (automática)    │
   │                                               │
   │       [  REGISTRAR MERMA  ]   [ Cancelar ]    │
   │                                               │
   │  * Descuenta stock y guarda en tabla Mermas.  │
   └──────────────────────────────────────────────┘
```

---

### 4.5. Mockup complementario — Gastos Operativos (`FrmGastosOperativos`)

```
┌──────────────────────────────────────────────────────┐
│  GASTOS OPERATIVOS                              ─ ☐ ✕ │
├──────────────────────────────────────────────────────┤
│   Descripción [ Factura de luz       ]               │
│   Monto       [ S/ 15.000 ]   Fecha [ 23/06/2026 ]   │
│        [ + Registrar Gasto ]                         │
│   ┌──────────────────┬──────────┬─────────────┐      │
│   │ Descripción      │ Monto    │ Fecha       │      │
│   ├──────────────────┼──────────┼─────────────┤      │
│   │ Factura de luz   │ S/ 15.000│ 23/06/2026  │      │
│   │ Gas              │ S/ 8.000 │ 22/06/2026  │      │
│   └──────────────────┴──────────┴─────────────┘      │
└──────────────────────────────────────────────────────┘
```

### 4.6. Mockup complementario — Informe de Rentabilidad (`FrmInformeRentabilidad`)

```
┌───────────────────────────────────────────────────────────────┐
│  INFORME DE RENTABILIDAD — Rango: HOY (23/06/2026)       ─ ☐ ✕ │
├───────────────────────────────────────────────────────────────┤
│   (+) Ingresos por Ventas .................  S/ 200.000        │
│   (−) Costo de Insumos (CMV) ..............  S/ 70.000         │
│   (−) Costo de Mermas .....................  S/ 5.000          │
│   (−) Gastos Operativos ...................  S/ 15.000         │
│   (±) Balance de Delivery .................  S/ 5.000  🟢      │
│        ( cobrado S/ 30.000 − pagado S/ 25.000 )                │
│   ─────────────────────────────────────────────────           │
│   ═══  RENTABILIDAD NETA  ═══  .............  S/ 115.000  🟢   │
│                                                                │
│   Margen bruto: S/ 130.000   |   Margen %: 57.5%               │
│   Pedidos: 20   |   Ticket promedio: S/ 10.000                 │
│                                                                │
│        [ Exportar ]      [ Cerrar ]                            │
└───────────────────────────────────────────────────────────────┘
```

---

## 5. RESUMEN DE DECISIONES Y RESTRICCIONES

| Tema | Decisión |
|---|---|
| **Git** | ❌ No se usa. Sin `git init`, sin `.gitignore`, sin commits. Manejo manual en disco. |
| **Seguridad** | Texto plano. Sin hashing/JWT/encriptación. Solo fines educativos. |
| **Idioma** | 100% español: clases, propiedades, tablas, comentarios. |
| **Capas** | 3 proyectos físicos con dependencia unidireccional estricta. |
| **EF Core** | Code-First → SQL Server. **BD real creada y sembrada.** |
| **BD real** | ✅ `DarkKitchenDB` en `localhost\SQLEXPRESS`. Migración `InyeccionMasivaDatosReales` aplicada. |
| **Datos** | Lote masivo sembrado con `HasData`: 1 usuario (`admin`/`admin123`), 15 ingredientes, 29 productos (incl. Fanta 1.5 L), 57 recetas, 16 combos, 15 clientes, 15 pedidos, 24 detalles. |
| **Transacciones** | Venta y Merma se ejecutan de forma transaccional (consistencia de stock). |
| **Precios** | Se congelan en `DetallePedido.PrecioUnitario` al confirmar el pedido. |
| **Combos** | Tabla `ComboDetalle`. Al vender un combo se explotan sus componentes y se descuenta la receta de cada uno (`CalculadoraRecetas`). |

---

## 6. ESTADO DE IMPLEMENTACIÓN

| Paso | Estado |
|---|---|
| 1. Solución `DarkKitchen.slnx` + 3 proyectos (.NET 10) | ✅ Hecho |
| 2. Referencias entre capas (WinForms → Negocio → Datos) | ✅ Hecho |
| 3. Paquetes EF Core en `DarkKitchen.Datos` (SqlServer + Design, v10.0.9) | ✅ Hecho |
| 4. Las 9 entidades + `ContextoBaseDatos` (Fluent API) | ✅ Hecho |
| 5. Migración / BD real en SQL Server | ✅ Hecho (`localhost\SQLEXPRESS`, migración aplicada) |
| 6. Los 4 servicios especializados + `ServicioUsuarios` (auth) | ✅ Hecho y verificado |
| 7. Formularios WinForms con tema oscuro, conectados a servicios | ✅ Hecho |
| 8. Datos de prueba | ✅ Lote masivo sembrado (reemplaza la regla Lienzo en Blanco a pedido del usuario) |
| 9. Tabla `ComboDetalle` + lógica de descuento de combos | ✅ Hecho y verificado |

### 6.1. Decisiones de implementación

- **Base de datos real SQL Server:** el composition root
  `DarkKitchen.Negocio/Infraestructura/FabricaServicios.cs` crea el `ContextoBaseDatos`
  contra `localhost\SQLEXPRESS` (cadena de conexión en `OnConfiguring`). La estructura y
  los datos se generan por migraciones de EF Core (Code-First + `HasData`).
  > Nota histórica: durante la fase de esqueleto se usó el proveedor InMemory para correr
  > sin BD; al inicializar los datos reales se migró el runtime a SQL Server.
- **Composition root en Negocio (no en WinForms):** la capa de Presentación nunca
  instancia el contexto; obtiene servicios listos vía `FabricaServicios.CrearContenedor()`.
- **`ServicioUsuarios`:** servicio auxiliar de acceso (login/registro en texto plano),
  separado de los 4 servicios especializados de negocio.
- **Métodos de catálogo:** altas y listados de ingredientes, productos, recetas y
  gastos se exponen como métodos de los servicios correspondientes, para que cada
  formulario hable solo con la capa de Negocio.
- **Combos (`ComboDetalle`):** `CalculadoraRecetas` explota recursivamente un combo a
  sus productos componentes y suma la receta de cada uno; la usan tanto el descuento de
  stock (`GestorInventario`) como el costo de insumos / CMV (`AnalistaFinanciero`).
- **Verificación contra SQL Server:** Informe HOY → Ingresos S/61.00, CMV S/25.27
  (con combos explotados), Rentabilidad S/35.73; Informe Mes → S/303.50 en 15 pedidos.
  Conteos sembrados confirmados.

### 6.2. Cómo recrear la base de datos (si hiciera falta)

```bash
dotnet tool install --global dotnet-ef          # si no está instalada
dotnet ef database update -p DarkKitchen.Datos -s DarkKitchen.Datos
```

> El stock sembrado es el "stock inicial de almacén"; los 15 pedidos históricos NO lo
> descuentan retroactivamente. Los pedidos nuevos tomados desde la app SÍ descuentan
> stock (incluyendo la explosión de combos).
