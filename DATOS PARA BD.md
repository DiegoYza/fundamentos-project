# INSTRUCCIONES DE CONFIGURACIÓN E INYECCIÓN MASIVA DE DATOS REALES

Este documento contiene las especificaciones para configurar el DbContext, las entidades y la inyección masiva de un lote mínimo de 15 registros por entidad con historial de ventas peruano.

---

## 1. ACTUALIZACIÓN DEL MODELO DE DATOS (EF CORE C#)

Asegurar la tabla intermedia `ComboDetalle` en la capa de Datos:
- `ComboId` (int, FK a Producto)
- `ProductoComponenteId` (int, FK a Producto)
- `Cantidad` (int)

Regra de Descuento: Al venderse un producto, si existe en `ComboDetalle`, se itera por sus componentes y se descuentan los insumos de la tabla `Recetas` multiplicados por la cantidad del componente.

---

## 2. INGREDIENTES E INSUMOS (15 Registros Mínimos)
*Precios de mercado mayorista en Lima y stock inicial de almacén.*

| ID | Nombre Insumo | Stock Inicial | Unidad | Costo Unitario (S/) |
|----|--------------|---------------|--------|---------------------|
| 1  | Pan Brioche Especial | 200 | Unidades | S/ 0.80 |
| 2  | Carne de Res Formada (150g) | 180 | Unidades | S/ 2.50 |
| 3  | Presa / Filete de Pollo Broaster | 150 | Unidades | S/ 3.20 |
| 4  | Papa Canchán Limpia Cortada | 120.0 | Kg | S/ 3.00 |
| 5  | Salchicha Clásica San Fernando | 250 | Unidades | S/ 0.50 |
| 6  | Salchicha Frankfurter Suiza | 100 | Unidades | S/ 1.20 |
| 7  | Chorizo Parrillero Ahumado | 80 | Unidades | S/ 1.50 |
| 8  | Tocino Ahumado en Rebanadas | 120 | Unidades | S/ 0.80 |
| 9  | Queso Cheddar Láminas | 200 | Unidades | S/ 0.50 |
| 10 | Huevo Rosado Grande | 150 | Unidades | S/ 0.40 |
| 11 | Lechuga Orgánica (Picada) | 20.0 | Kg | S/ 3.00 |
| 12 | Tomate Italiano (Rodajas) | 25.0 | Kg | S/ 2.50 |
| 13 | Aceite Vegetal de Cocina | 40.0 | Litros | S/ 7.00 |
| 14 | Bebidas Personales (Variadas) | 150 | Unidades | S/ 1.50 |
| 15 | Bebidas Grandes 1.5 L (Variadas) | 80 | Unidades | S/ 4.50 |

---

## 3. CATÁLOGO DE PRODUCTOS Y RECETAS (20 Registros)

### Productos Individuales (IDs 1 al 21)
1. **Hamburguesa Clásica** | Venta: S/ 8.00 | Receta: 1 Pan (1), 1 Carne (2), 0.150 Kg Papa (4), 0.020 Kg Lechuga (11), 0.020 Kg Tomate (12).
2. **Hamburguesa Royal** | Venta: S/ 10.00 | Receta: 1 Pan (1), 1 Carne (2), 1 Queso (9), 1 Huevo (10), 0.150 Kg Papa (4).
3. **Hamburguesa Suprema** | Venta: S/ 12.00 | Receta: 1 Pan (1), 1 Carne (2), 1 Queso (9), 1 Huevo (10), 1 Tocino (8), 0.150 Kg Papa (4).
4. **Hamburguesa Broaster** | Venta: S/ 10.00 | Receta: 1 Pan (1), 1 Filete Broaster (3), 0.150 Kg Papa (4), 0.020 Kg Lechuga (11).
5. **Salchipapa Clásica** | Venta: S/ 8.00 | Receta: 0.250 Kg Papa (4), 2 Salchicha Clásica (5).
6. **Salchipapa Royal** | Venta: S/ 10.00 | Receta: 0.250 Kg Papa (4), 2 Salchicha Clásica (5), 1 Huevo (10), 1 Queso (9).
7. **Salchipapa Frankfurter** | Venta: S/ 12.00 | Receta: 0.250 Kg Papa (4), 1.5 Salchicha Frankfurter (6), 1 Chorizo (7), 1 Tocino (8).
8. **Mega Salchipapa** | Venta: S/ 18.00 | Receta: 0.500 Kg Papa (4), 2 Salchicha Clásica (5), 1.5 Salchicha Frankfurter (6), 1 Chorizo (7), 1 Tocino (8), 1 Huevo (10), 1 Queso (9).
9. **Salchibroaster** | Venta: S/ 13.00 | Receta: 0.250 Kg Papa (4), 1.5 Salchicha Clásica (5), 1 Presa Broaster (3).
10. **Alita Broaster** | Venta: S/ 6.00 | Receta: 1 Presa Broaster (3), 0.150 Kg Papa (4).
11. **Pierna Broaster** | Venta: S/ 8.00 | Receta: 1 Presa Broaster (3), 0.150 Kg Papa (4).
12. **Entrepierna Broaster** | Venta: S/ 9.00 | Receta: 1 Presa Broaster (3), 0.150 Kg Papa (4).
13. **Pecho Broaster** | Venta: S/ 10.00 | Receta: 1 Presa Broaster (3), 0.150 Kg Papa (4).
14. **Ensalada de Lechuga y Tomate** | Venta: S/ 4.00 | Receta: 0.150 Kg Lechuga (11), 0.100 Kg Tomate (12).
15. **Agua Mineral Personal** | Venta: S/ 2.50 | Receta: 1 Bebida Personal (14).
16. **Inca Kola Personal** | Venta: S/ 4.00 | Receta: 1 Bebida Personal (14).
17. **Coca-Cola Personal** | Venta: S/ 4.00 | Receta: 1 Bebida Personal (14).
18. **Fanta Personal** | Venta: S/ 4.00 | Receta: 1 Bebida Personal (14).
19. **Inca Kola 1.5 L** | Venta: S/ 10.00 | Receta: 1 Bebida 1.5 L (15).
20. **Coca-Cola 1.5 L** | Venta: S/ 10.00 | Receta: 1 Bebida 1.5 L (15).

### Productos Tipo Combo (IDs 21 al 28 - Configurar ComboDetalle)
21. **Combo Hamburguesa Clásica + Gaseosa** | Venta: S/ 11.00 -> Componentes: 1x Prod ID 1, 1x Prod ID 16
22. **Combo Hamburguesa Royal + Gaseosa** | Venta: S/ 13.00 -> Componentes: 1x Prod ID 2, 1x Prod ID 16
23. **Combo Hamburguesa Suprema + Gaseosa** | Venta: S/ 15.00 -> Componentes: 1x Prod ID 3, 1x Prod ID 17
24. **Combo Hamburguesa Broaster + Gaseosa** | Venta: S/ 13.00 -> Componentes: 1x Prod ID 4, 1x Prod ID 18
25. **Combo Salchipapa Clásica + Gaseosa** | Venta: S/ 11.00 -> Componentes: 1x Prod ID 5, 1x Prod ID 16
26. **Combo Salchipapa Royal + Gaseosa** | Venta: S/ 13.00 -> Componentes: 1x Prod ID 6, 1x Prod ID 17
27. **Combo Salchipapa Frankfurter + Gaseosa** | Venta: S/ 15.00 -> Componentes: 1x Prod ID 7, 1x Prod ID 16
28. **Combo Salchibroaster + Gaseosa** | Venta: S/ 16.00 -> Componentes: 1x Prod ID 9, 1x Prod ID 16

---

## 4. REGISTRO DE CLIENTES (15 Registros Peruanos)

| ID | Nombre Completo | Teléfono | Dirección | Distrito |
|----|-----------------|----------|-----------|----------|
| 1  | Juan Carlos Mendoza | 987654321 | Av. Universitaria 1420 | Los Olivos |
| 2  | María Alejandra Quispe | 912345678 | Jr. Puno 455 | Cercado de Lima |
| 3  | Gonzalo Flores Benites | 993882114 | Ca. Las Flores 321 | San Martín de Porres |
| 4  | Fiorella Tatiana Ramos | 955612344 | Av. Carlos Izaguirre 890 | Comas |
| 5  | Renzo Aldair Villanueva | 934771255 | Jr. Ancash 204 | Independencia |
| 6  | Christian Diaz Romero | 972114556 | Av. Túpac Amaru 3411 | Carabayllo |
| 7  | Milagros Elena Palomino | 922883411 | Ca. Tarapacá 102 | Breña |
| 8  | Kevin Alexander Castro | 961445223 | Av. Brasil 2300 | Jesús María |
| 9  | Diana Carolina Farfán | 941552336 | Jr. Junín 782 | Rímac |
| 10 | Luis Alberto Guerrero | 981223664 | Av. La Marina 1530 | San Miguel |
| 11 | Stephanie Sofia Rojas | 913442778 | Ca. Los Cedros 412 | Lince |
| 12 | Diego Armando Paredes | 994551332 | Jr. Huallaga 360 | Cercado de Lima |
| 13 | Vanessa Brigitte Ortiz | 952663114 | Av. Antúnez de Mayolo 650| Los Olivos |
| 14 | Bryan Smith Huamán | 931447885 | Ca. Bolognesi 190 | Independencia |
| 15 | Camila Fernanda Torres | 974226113 | Av. Gran Chimú 840 | San Juan de Lurigancho |

---

## 5. HISTORIAL HISTÓRICO DE VENTAS (15 Pedidos Simulados)
*Fechas distribuidas estratégicamente en junio de 2026 para alimentar reportes.*

1. **Pedido 1 (Hace 18 días - 05/06/2026) - Cliente ID 1**
   - Detalle: 1x Combo Hamburguesa Royal + Gaseosa (S/ 13.00)
   - Notas: "Con bastante tártara, sin ensalada." | Total: S/ 13.00 | Estado: Entregado
2. **Pedido 2 (Hace 15 días - 08/06/2026) - Cliente ID 2**
   - Detalle: 1x Mega Salchipapa (S/ 18.00) + 1x Inca Kola 1.5 L (S/ 10.00)
   - Notas: "Todas las cremas, vinagreta aparte." | Total: S/ 28.00 | Estado: Entregado
3. **Pedido 3 (Hace 12 días - 11/06/2026) - Cliente ID 3**
   - Detalle: 2x Hamburguesa Suprema (S/ 24.00) + 1x Agua Mineral (S/ 2.50)
   - Notas: "Bien frito el tocino, con mayonesa." | Total: S/ 26.50 | Estado: Entregado
4. **Pedido 4 (Hace 10 días - 13/06/2026) - Cliente ID 4**
   - Detalle: 1x Combo Salchibroaster + Gaseosa (S/ 16.00)
   - Notas: "Con ocopa y mayonesa." | Total: S/ 16.00 | Estado: Entregado
5. **Pedido 5 (Hace 8 días - 15/06/2026) - Cliente ID 5**
   - Detalle: 1x Pecho Broaster (S/ 10.00) + 1x Hamburguesa Clásica (S/ 8.00)
   - Notas: "Sin mostaza, harto ají pollero." | Total: S/ 18.00 | Estado: Entregado
6. **Pedido 6 (Hace 6 días - 17/06/2026) - Cliente ID 6**
   - Detalle: 2x Salchipapa Clásica (S/ 16.00) + 1x Coca-Cola Personal (S/ 4.00)
   - Notas: "Solo ketchup y mayonesa." | Total: S/ 20.00 | Estado: Entregado
7. **Pedido 7 (Hace 5 días - 18/06/2026) - Cliente ID 7**
   - Detalle: 1x Combo Hamburguesa Suprema + Gaseosa (S/ 15.00)
   - Notas: "Con todas las cremas y ensalada." | Total: S/ 15.00 | Estado: Entregado
8. **Pedido 8 (Hace 4 días - 19/06/2026) - Cliente ID 8**
   - Detalle: 1x Salchipapa Frankfurter (S/ 12.00) + 1x Alita Broaster (S/ 6.00)
   - Notas: "Papas bien crocantes." | Total: S/ 18.00 | Estado: Entregado
9. **Pedido 9 (Hace 3 días - 20/06/2026) - Cliente ID 9**
   - Detalle: 1x Combo Hamburguesa Broaster + Gaseosa (S/ 13.00)
   - Notas: "Harto ají pollero." | Total: S/ 13.00 | Estado: Entregado
10. **Pedido 10 (Hace 2 días - 21/06/2026) - Cliente ID 10**
    - Detalle: 1x Mega Salchipapa (S/ 18.00) + 1x Fanta 1.5 L (S/ 10.00)
    - Notas: "Para llevar, cubiertos y servilletas." | Total: S/ 28.00 | Estado: Entregado
11. **Pedido 11 (Ayer - 22/06/2026) - Cliente ID 11**
    - Detalle: 1x Combo Salchipapa Royal + Gaseosa (S/ 13.00)
    - Notas: "Con tártara y vinagreta." | Total: S/ 13.00 | Estado: Entregado
12. **Pedido 12 (Ayer - 22/06/2026) - Cliente ID 12**
    - Detalle: 3x Pierna Broaster (S/ 24.00) + 1x Inca Kola 1.5 L (S/ 10.00)
    - Notas: "Ensalada aparte por favor." | Total: S/ 34.00 | Estado: Entregado
13. **Pedido 13 (Hoy - 23/06/2026) - Cliente ID 13**
    - Detalle: 1x Combo Salchipapa Frankfurter + Gaseosa (S/ 15.00)
    - Notas: "Duplicar tártara." | Total: S/ 15.00 | Estado: Entregado
14. **Pedido 14 (Hoy - 23/06/2026) - Cliente ID 14**
    - Detalle: 2x Hamburguesa Clásica (S/ 16.00) + 2x Inca Kola Personal (S/ 8.00)
    - Notas: "Sin ensalada, full cremas." | Total: S/ 24.00 | Estado: Entregado
15. **Pedido 15 (Hoy - 23/06/2026) - Cliente ID 15**
    - Detalle: 1x Mega Salchipapa (S/ 18.00) + 1x Ensalada Adicional (S/ 4.00)
    - Notas: "Bien despachado de chorizo." | Total: S/ 22.00 | Estado: Entregado

---

## 6. INSTRUCCIÓN DIRECTA PARA LA TERMINAL DE CLAUDE CODE

Copia y dale esta orden a Claude Code:
1. Lee las colecciones del archivo `CONFIG_INICIAL_BD.md`.
2. Modifica el método `OnModelCreating` de tu `DbContext` implementando `HasData` para mapear los 15 elementos de Insumos, los Productos (con sus recetas e intermedia ComboDetalle), los 15 Clientes y los 15 Pedidos con sus respectivas fechas.
3. Ejecuta en la consola de comandos de .NET de forma autónoma:
```bash
   dotnet ef migrations add InyeccionMasivaDatosReales
   dotnet ef database update