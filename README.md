# Cafetería Universitaria
### Menú, pedidos, tickets y cierre del día

```
------------------------------------------------------------
  ISW-123 · Programación Media · Proyecto final
  Universidad Central del Este (UCE)
  Frankeny Antonio Castillo Paniagua · Matrícula 2025-0794
  Defensa: 12 de diciembre de 2026
------------------------------------------------------------
```

Sistema de caja para la cafetería de la universidad, hecho en **C# con Windows Forms (.NET 10)**, en **tres capas** (tres proyectos) y con base de datos en **SQL Server**.

El administrador arma el menú del día (productos, porciones y combos). Las cajeras toman los pedidos, aplican los descuentos, cobran en efectivo e imprimen el ticket. Al terminar su turno, cada cajera cuadra su efectivo. Al final del día, el administrador saca el reporte y cierra la caja.

---

## Contenido

1. [Pantallas](#1-pantallas)
2. [Reglas de negocio](#2-reglas-de-negocio)
3. [Arquitectura en tres capas](#3-arquitectura-en-tres-capas)
4. [Base de datos](#4-base-de-datos)
5. [Cómo ejecutarlo](#5-cómo-ejecutarlo)
6. [Requisitos del curso y dónde están](#6-requisitos-del-curso-y-dónde-están)
7. [Archivos que genera el programa](#7-archivos-que-genera-el-programa)
8. [Bitácora](#8-bitácora)

---

## 1. Pantallas

| Pantalla | Quién la usa | Qué hace |
|---|---|---|
| **Carga** | Todos | Prueba la conexión con SQL Server antes de abrir el sistema. Si falla, pregunta si reintentar. |
| **Inicio de sesión** | Todos | Usuario y contraseña (hash SHA-256). Bloquea la caja 1 minuto después de 3 intentos fallidos. Si la clave es temporal, obliga a cambiarla. |
| **Principal** | Todos | Menú lateral según el rol, cambio de cajero, cierre de turno, fecha, reloj y estado de la conexión. |
| **Cerrar mi turno** | Todos | El cajero escribe cuánto efectivo contó; el sistema lo compara con lo que cobró en su turno y dice si cuadra, sobra o falta. Si hay diferencia, pide una nota. |
| **Caja** | Todos | Productos por categoría, pedido con − / + / ✕, tipo de cliente, descuentos, billetes rápidos, devuelta, cobro, ticket imprimible y cancelación con motivo. Avisa cuando quedan pocas porciones. |
| **Pedidos del día** | Todos | Pedidos de un día con su estado, filtro y búsqueda; marcar *Entregado* y ver o imprimir la copia del ticket. |
| **Menú y porciones** | Administrador | Crear y editar productos, cambiar precios, reponer porciones, sacar del menú, y armar o editar combos. |
| **Usuarios** | Administrador | Crear, editar y desactivar usuarios. La clave que pone el administrador es temporal. |
| **Cierre del día** | Administrador | Reporte con botón Actualizar que muestra el avance y se puede detener; totales por categoría y por cajero; los cuadres de cada turno con su sobrante o faltante; imprimir o PDF; cerrar la caja. |

---

## 2. Reglas de negocio

| | Regla | Dónde se cumple |
|---|---|---|
| **RN1** | Descuento según el cliente: **Estudiante 10 %** (la cajera verifica el carnet físico), **Docente / Empleado 5 %**, Visitante 0 %. | `Pedido.PorcentajeDescuento` (switch con patrones) |
| **RN2** | No se venden más porciones de las que quedan. Se revisa al armar el pedido y otra vez en la base al cobrar, por si otra caja vendió primero. | `Pedido.ValidarPorciones` y `PedidoCD.GuardarPagadoAsync` (`UPDATE … WHERE disponible >= @cantidad`) |
| **RN3** | No se cobra un pedido vacío y el efectivo recibido debe cubrir el total; se calcula la devuelta. | `GestorCaja.ValidarCobro` |
| **RN4** | Estados: **Abierto → Pagado → Entregado**, o **Abierto → Cancelado**. Solo un pedido abierto se cambia o se cancela, y cancelar exige motivo. | `Pedido.ValidarAbierto`, `GestorCaja.CancelarAsync`, `GestorPedidos.MarcarEntregadoAsync` |
| **RN5** | **Combos** que arma el administrador con un precio especial, menor que la suma de sus productos. El combo usa las porciones de lo que lleva. | `Combo` (hija de `Producto`), `GestorProductos.Validar`, `ComboCD` |

**Reglas extra**

- El descuento de estudiante se da solo si presenta su carnet en la caja; la cafetería es un concesionario y no tiene acceso al registro de la UCE, así que el sistema no guarda la matrícula.
- Solo se paga en efectivo.
- Solo el administrador ve *Menú y porciones*, *Usuarios* y *Cierre del día*.
- La clave que el administrador le pone a otro usuario es **temporal**: hay que cambiarla al entrar. Así el administrador no puede entrar como un cajero sin que este se entere.
- Siempre debe quedar un administrador activo, y nadie puede desactivarse a sí mismo.
- Dos cierres, como en un negocio real: cada **cajero cierra su turno** (cuadre de su efectivo) y el **administrador cierra el día**. Si hay sobrante o faltante, el cajero debe explicarlo; el cierre del día avisa qué cajeros no han cerrado su turno.
- Hay un solo cierre por día. Después del cierre, la Caja ya no cobra ese día.
- No se puede cambiar de cajero ni salir con un pedido sin cobrar.
- Los productos y usuarios **no se borran**: se desactivan, para que las ventas viejas sigan completas.

---

## 3. Arquitectura en tres capas

La solución `CafeteriaUniversitaria.slnx` tiene **tres proyectos**:

```
 CapaPresentacion  (Windows Forms App)    → las pantallas: muestran y piden datos
        │  referencia a ↓            ↘
 CapaNegocios      (Biblioteca de clases) → las reglas: valida, calcula y decide
        │  referencia a ↓
 CapaDatos         (Biblioteca de clases) → SQL Server: consultas con parámetros
```

- **CapaDatos:** `Conexion`, la interfaz `ICrudAsync<T>` y una clase `…CD` por tabla (`UsuarioCD`, `ProductoCD`, `ComboCD`, `PedidoCD`, `CierreCD`, `CuadreCD`). Sus entidades se escriben con guion bajo (`_Usuario`, `_Producto`, `_Pedido`…). Solo habla con la base: no tiene reglas de negocio.
- **CapaNegocios:** las clases del negocio (`Producto` y sus hijas, `Pedido`, `Usuario`…), los enums y un **gestor** por pantalla (`GestorLogin`, `GestorProductos`, `GestorCaja`, `GestorPedidos`, `GestorUsuarios`, `GestorCuadre`, `GestorCierre`). Aquí están todas las reglas.
- **CapaPresentacion:** los formularios. Nunca hablan directo con la base: siempre pasan por un gestor.

---

## 4. Base de datos

Script: [`BaseDeDatos/CafeteriaUniversitaria.sql`](BaseDeDatos/CafeteriaUniversitaria.sql). Crea la base **CAFETERIAUNIVERSITARIA** desde cero, con datos de ejemplo.

| Tabla | Para qué |
|---|---|
| `USUARIO` | Quién entra al sistema: rol, clave en hash SHA-256, si está activo y si su clave es temporal. |
| `PRODUCTO` | El menú: categoría, tipo (comida preparada, empacado o combo), precio y porciones disponibles. |
| `COMBO_DETALLE` | Qué productos lleva cada combo y cuántos. |
| `ventas.PEDIDO` | Cada pedido: cajero, tipo de cliente, estado, subtotal, descuento, total (columna calculada), efectivo y motivo si se canceló. |
| `ventas.DETALLE_PEDIDO` | Las líneas de cada pedido, con el precio del momento de la venta. |
| `ventas.CIERRE` | Un cierre por día (`UNIQUE` en la fecha): quién lo hizo y los totales. |
| `ventas.CUADRE` | Cada cierre de turno: el cajero, lo que dice el sistema, lo que contó y la diferencia (columna calculada). |

---

## 5. Cómo ejecutarlo

**Se necesita:** Windows 10 u 11, **Visual Studio 2026** con *Desarrollo de escritorio .NET* (.NET 10), **SQL Server** y **SQL Server Management Studio**.

1. Clonar el repositorio y abrir `CafeteriaUniversitaria.slnx`.
2. En SSMS, abrir `BaseDeDatos/CafeteriaUniversitaria.sql` y ejecutarlo **completo** (Ctrl + A → F5).
3. Si SQL Server no es la instancia local por defecto (`.`), cambiar el `Server=` en `CapaDatos/Conexion.cs`.
4. Poner **CapaPresentacion** como proyecto de inicio y pulsar **F5**. El paquete `Microsoft.Data.SqlClient` se descarga solo.

**Usuarios de prueba**

| Usuario | Clave | Rol |
|---|---|---|
| `frankeny` | `010203` | Administrador |
| `cajero1` | `cajero2026` | Cajero |

**Para probar rápido:** en la Caja, el *Locrio de pollo* sale agotado y el *Flan de vainilla* (y el *Combo merienda*, que lo lleva) sale con pocas porciones.

---

## 6. Requisitos del curso y dónde están

Cada uno está marcado en el código con un comentario `// TODO: Concepto - …`. Con **Ver → Lista de tareas** de Visual Studio se ven todos juntos.

| Requisito | Dónde |
|---|---|
| **Programación orientada a objetos** · encapsulación | Entidades de CapaDatos (`_Usuario`, `_Producto`, `_Pedido`…): atributos privados con propiedades. `Pedido`: las líneas son privadas y solo cambian con métodos que validan. |
| **Herencia** | `ComidaPreparada`, `ProductoEmpacado` y `Combo` heredan de `Producto` (`CapaNegocios/Producto.cs`). `BotonProducto` hereda de `Button`. |
| **Clase abstracta** | `Producto` (`CapaNegocios/Producto.cs`) |
| **Polimorfismo** | `Tipo`, `Medida` y `LimitePocas` (abstractas); `Disponible` (virtual: el `Combo` la calcula); `BotonProducto.OnPaint` |
| **Enum** | `RolUsuario`, `CategoriaProducto`, `TipoProducto`, `TipoCliente`, `EstadoPedido` |
| **record** | `ResultadoLogin`, `ResultadoOperacion`, `ResultadoCobro`, `ResultadoGuardarPedido`, `ResumenDia`, `AvanceCierre`, `TurnoActual` |
| **Interfaz propia y genérica** | `ICrudAsync<T>` (`CapaDatos/ICrudAsync.cs`), la implementan `UsuarioCD` y `ProductoCD` |
| **IComparable** | `Producto : IComparable<Producto>`: ordena por categoría y nombre con `Sort()` |
| **IEnumerable** | `Pedido : IEnumerable<LineaPedido>`: el pedido se recorre con `foreach` (`FrmCaja.MostrarPedido`, `Ticket.Generar`) |
| **Atributo propio + reflection** | `[Etiqueta("…")]` en los enums (`CapaNegocios/Etiqueta.cs`); `ObtenerEtiqueta()` lo lee con `GetCustomAttribute` |
| **Métodos de extensión** (2) | `ToSha256()` en `ExtensionesTexto.cs` y `ObtenerEtiqueta()` en `Etiqueta.cs` |
| **Excepciones propias** (2) | `ErrorConexionException` y `PorcionesInsuficientesException` (RN2) |
| **try / catch** | En todos los gestores (`SqlException` → `ErrorConexionException`) y en cada pantalla. Manejo global en `Program.cs` con `RegistroErrores`. |
| **async / await** | Todas las consultas a la base (`…Async` en CapaDatos), la pantalla de carga, el guardado del ticket y los reportes |
| **async con progreso y cancelación** | `GestorCierre.GenerarAsync(dia, IProgress<AvanceCierre>, CancellationToken)` y `FrmCierre` (avance en texto; el botón Actualizar cambia a Detener) |
| **Evento propio con 2 suscriptores** | `GestorCaja.PorcionesBajas` (`EventHandler<PorcionesBajasEventArgs>`): lo escuchan `FrmCaja.MostrarAvisoPorciones` y `RegistroAvisos.Anotar` |
| **switch con patrones** | `Pedido.PorcentajeDescuento` (patrón de propiedades `{ EstaVacio: true }`) y `GestorCuadre.DescribirDiferencia` (patrones relacionales `> 0` / `< 0`). Los demás son `switch` normales: `Pedido.DescuentoPara`, `Producto.Crear`, `FrmPedidos.ColorDeEstado` |
| **Lambdas para filtrar** | `GestorCaja.ProductosDe` (`menu.FindAll(p => p.Activo && p.Categoria == categoria)`) y `FrmProductos.MostrarLista` (`FindAll(p => p.Activo)`) |
| **Dictionary** | `GestorProductos.ObtenerTodosAsync` (productos por número), `Pedido.PorcionesNecesarias`, `GestorCierre` (por categoría y por cajero) |
| **StringBuilder con formato es-DO** | `Ticket.Generar`, `GestorCierre.ArmarTexto`, `RegistroErrores` |
| **Búsqueda sin importar mayúsculas** | `GestorProductos.Filtrar` y `GestorPedidos.Filtrar` (también ignoran tildes: "mangu" encuentra "Mangú"), `FrmUsuarios` |
| **Transacciones** | `PedidoCD.GuardarPagadoAsync` y `ComboCD.GuardarAsync` (`BeginTransaction` / `Commit` / `Rollback`) |
| **Base de datos SQL Server** | 7 tablas con llaves, `UNIQUE`, `CHECK`, valores por defecto, esquema `ventas` y columnas calculadas |

---

## 7. Archivos que genera el programa

Se crean solos junto al `.exe` (`CapaPresentacion\bin\Debug\net10.0-windows\`):

| Carpeta | Qué guarda |
|---|---|
| `Tickets\` | Un `.txt` por cada pedido cobrado (`ticket_000012.txt`) |
| `Cierres\` | El reporte de cada cierre (`cierre_2026-12-03.txt`) |
| `Avisos\` | Los avisos de porciones bajas del día (segundo suscriptor del evento) |
| `Errores\` | Cualquier error inesperado, con fecha, usuario y dónde pasó |

Los tickets y el cierre también se imprimen o se guardan en **PDF** con *Imprimir / PDF* (impresora *Microsoft Print to PDF*).

---

## 8. Bitácora

El avance día a día, con los problemas y cómo se resolvieron, está en [`BITACORA.md`](BITACORA.md).
