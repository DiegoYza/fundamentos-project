# Explicación del Proyecto DarkKitchen - Sistema de Gestión

## 📋 ¿Qué es este proyecto?

Este es un **Sistema de Gestión** llamado **DarkKitchen** que está programado en **C#**. Está diseñado para administrar operaciones de una cocina, como ordenes, inventario o productos.

El proyecto está dividido en **3 carpetas principales** que trabajan juntas como un equipo. Cada una tiene su propio trabajo especifico.

---

## 🏗️ Las 3 Capas del Proyecto (El Equipo)

Imagina que el proyecto es como un restaurante:
- **Los clientes** hablan con el **mesero** (interfaz)
- El **mesero** le dice a la **cocina** lo que necesita (lógica)
- La **cocina** va al **almacén** a buscar los ingredientes (datos)

### 1️⃣ **DarkKitchen.WinForms** - La Interfaz (Lo que ves en pantalla)

**¿Qué es?** Es la cara del programa. Todo lo que ves y con lo que haces clic.

**Carpetas dentro:**
- **Formularios/** - Son las ventanas del programa (como pantallas). Por ejemplo: ventana para ver órdenes, ventana para agregar productos, etc.
- **Tema/** - Los estilos visuales. Colores, fuentes, diseño para que se vea bonito.

**¿Para qué sirve?** Es como la puerta del restaurante. Es por donde entra la información del usuario y por donde salen los resultados visibles.

---

### 2️⃣ **DarkKitchen.Negocio** - La Lógica (El cerebro del programa)

**¿Qué es?** Es donde suceden todos los cálculos y decisiones del programa. Es el "cerebro".

**Carpetas dentro:**

- **Servicios/** - Son máquinas que hacen tareas específicas. Por ejemplo:
  - Servicio de órdenes: maneja todo sobre las órdenes
  - Servicio de productos: maneja productos
  - Cada servicio tiene reglas (como "no puedes crear una orden sin cliente")

- **DTOs/** - Significa "Objeto de Transferencia de Datos". Son moldes para transportar información. Imagina que son cajas estandarizadas para enviar datos de un lado a otro sin que se rompan.

- **Enums/** - Son listas fijas de opciones. Por ejemplo: Estados de una orden (Pendiente, En preparación, Completada, Cancelada). Son como opciones predefinidas que no pueden cambiar.

- **Infraestructura/** - Son herramientas técnicas que ayudan a que todo funcione. Por ejemplo: configuraciones, conexiones, utilidades especiales.

- **Utilidades/** - Son funciones pequeñas que ayudan en muchos lados. Como funciones para validar datos, convertir formatos, etc.

**¿Para qué sirve?** Es la inteligencia. Aquí se toman las decisiones, se validan los datos, se calculan costos, etc. Es el corazón del programa.

---

### 3️⃣ **DarkKitchen.Datos** - La Base de Datos (El almacén)

**¿Qué es?** Es donde se guarda TODA la información del programa. Como un archivo gigante que nunca se olvida.

**Carpetas dentro:**

- **Entidades/** - Son las "cosas" que guardamos. Por ejemplo:
  - Clientes (con nombre, teléfono, dirección)
  - Órdenes (con número, fecha, total)
  - Productos (con nombre, precio, descripción)
  
  Cada entidad es como una tabla en una base de datos.

- **Contexto/** - Es la puerta hacia la base de datos. Es lo que conecta el programa con la base de datos. Sin esto, no podríamos guardar ni leer datos.

- **Migrations/** - Son los "diarios de cambios" de la base de datos. Cada vez que cambiamos la estructura (agregamos una nueva tabla o columna), se registra aquí. Es como un historial que permite actualizar la base de datos sin perder datos.

**¿Para qué sirve?** Es el almacén. Aquí se guardan todos los clientes, órdenes, productos, etc. Sin esto, cuando cierras el programa se pierde todo.

---

## 🔗 ¿Cómo trabajan juntas estas 3 capas?

```
┌─────────────────────────────────────┐
│   WinForms (Lo que ves)             │
│   - Formularios (ventanas)          │
│   - Tema (estilos/colores)          │
└──────────────┬──────────────────────┘
               ↓ (Usuario hace clic)
┌─────────────────────────────────────┐
│   Negocio (El cerebro)              │
│   - Servicios (hacen tareas)        │
│   - DTOs (transportan datos)        │
│   - Enums (opciones fijas)          │
│   - Utilidades (funciones útiles)   │
└──────────────┬──────────────────────┘
               ↓ (Pide/guarda datos)
┌─────────────────────────────────────┐
│   Datos (El almacén)                │
│   - Entidades (tablas)              │
│   - Contexto (conexión)             │
│   - Migrations (historial)          │
└─────────────────────────────────────┘
```

**Ejemplo de flujo:**
1. El usuario hace clic en "Crear nueva orden" (WinForms)
2. El sistema valida que los datos sean correctos (Negocio)
3. Se guarda la orden en la base de datos (Datos)
4. La pantalla se actualiza mostrando la nueva orden (WinForms)

---

## 📁 Archivos Importantes en la Raíz

- **DarkKitchen.slnx** - Es el archivo que abre todo el proyecto en Visual Studio
- **PROYECTO_DARK_KITCHEN.md** - Documentación completa del proyecto
- **DATOS PARA BD.md** - Información sobre los datos y la estructura de la base de datos

---

## 🎯 Resumen Simple

| Carpeta | Nombre Técnico | Trabajo | Ejemplo |
|---------|---|---|---|
| **WinForms** | Presentación | Mostrar pantallas | Botones, ventanas, formularios |
| **Negocio** | Lógica | Pensar y decidir | Validar que el cliente exista antes de crear una orden |
| **Datos** | Persistencia | Guardar y recordar | Guardar clientes en la base de datos |

---

## 💡 Ventajas de organizar así

✅ **Fácil de entender** - Cada carpeta tiene una responsabilidad clara
✅ **Fácil de cambiar** - Si quieres cambiar los estilos, solo modificas la carpeta Tema
✅ **Fácil de probar** - Puedes probar la lógica sin necesidad de la interfaz
✅ **Reutilizable** - Si mañana quieres hacer una app web, puedes reutilizar toda la carpeta Negocio y Datos

---

**Creado para facilitar la comprensión del proyecto sin necesidad de conocimientos técnicos profundos.**
