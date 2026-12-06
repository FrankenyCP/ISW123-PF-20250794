/* =====================================================================
   CAFETERÍA UNIVERSITARIA — Base de datos del sistema
   Proyecto final ISW-123 · Frankeny Antonio Castillo Paniagua · 2025-0794
   ---------------------------------------------------------------------
   Reglas de nombres que seguí :
     - Las tablas van en MAYÚSCULAS y en singular: USUARIO, PRODUCTO.
     - Las columnas van en minúsculas y con guion bajo: id_usuario, fecha_hora.
     - Cada regla de la tabla tiene un nombre que dice qué es:
       PK_ = clave primaria, FK_ = clave foránea, UQ_ = no se repite,
       CK_ = condición que se debe cumplir, DF_ = valor por defecto.
   ---------------------------------------------------------------------
   Algunas columnas guardan un número en vez de un texto.
   Esto es lo que significa cada número (en C# serán enums):
     USUARIO.rol           1 = Administrador, 2 = Cajero
     PRODUCTO.categoria    1 = Desayuno, 2 = Almuerzo, 3 = Bebida, 4 = Merienda, 5 = Postre, 6 = Combo
     PRODUCTO.tipo         1 = Comida preparada (se cuenta por porciones del día)
                           2 = Producto empacado (se cuenta por unidades)
                           3 = Combo (lo arma el administrador; usa las porciones de sus productos)
     PEDIDO.tipo_cliente   1 = Estudiante, 2 = Docente o empleado, 3 = Visitante
     PEDIDO.estado         1 = Abierto, 2 = Pagado, 3 = Entregado, 4 = Cancelado
   ===================================================================== */


/* ---------------------------------------------------------------------
   1. Crear la base de datos desde cero
      Si ya existía, se borra y se crea limpia otra vez.
   --------------------------------------------------------------------- */
USE master;                                         -- nos salimos de nuestra base, porque no se puede borrar estando dentro
GO
-- Si la base está abierta en otra ventana de SSMS o en el programa, se cierran esas conexiones
-- (si no, SQL Server dice "Cannot drop database ... because it is currently in use")
IF DB_ID('CAFETERIAUNIVERSITARIA') IS NOT NULL
    ALTER DATABASE CAFETERIAUNIVERSITARIA SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
GO
DROP DATABASE IF EXISTS CAFETERIAUNIVERSITARIA;     -- si la base existe, la borra; si no existe, no pasa nada
GO
CREATE DATABASE CAFETERIAUNIVERSITARIA;             -- crea la base vacía
GO
USE CAFETERIAUNIVERSITARIA;                         -- entramos a la base: todo lo de abajo se crea aquí
GO


/* ---------------------------------------------------------------------
   2. Esquema "ventas"
      Es como una carpeta dentro de la base de datos. Ahí guardamos las
      tablas que tienen que ver con vender: PEDIDO, DETALLE_PEDIDO, CIERRE y CUADRE.
      Lleva GO porque SQL Server pide que se cree solo, sin nada más al lado.
   --------------------------------------------------------------------- */
CREATE SCHEMA ventas;
GO


/* ---------------------------------------------------------------------
   3. USUARIO — las personas que entran al sistema
   --------------------------------------------------------------------- */
CREATE TABLE USUARIO (
    id_usuario       INT IDENTITY(1,1) NOT NULL,     -- número de cada usuario; SQL Server lo pone solo (1, 2, 3...)
    nombre_completo  NVARCHAR(80)      NOT NULL,     -- nombre real; NVARCHAR porque lleva tildes y ñ
    nombre_usuario   VARCHAR(30)       NOT NULL,     -- lo que se escribe en el login
    contrasena_hash  CHAR(64)          NOT NULL,     -- la contraseña convertida en un código; nunca se guarda la clave real
    rol              TINYINT           NOT NULL,     -- 1 = Administrador, 2 = Cajero
    activo           BIT               NOT NULL      -- 1 = puede entrar, 0 = desactivado (no se borra)
        CONSTRAINT DF_USUARIO_activo DEFAULT 1,
    debe_cambiar_clave BIT             NOT NULL      -- 1 = la clave la puso el administrador: es temporal y hay que cambiarla al entrar
        CONSTRAINT DF_USUARIO_debe_cambiar_clave DEFAULT 0,

    CONSTRAINT PK_USUARIO PRIMARY KEY (id_usuario),
    CONSTRAINT UQ_USUARIO_nombre_usuario UNIQUE (nombre_usuario),      -- no pueden existir dos usuarios con el mismo login
    CONSTRAINT CK_USUARIO_rol CHECK (rol IN (1, 2))                    -- el rol solo puede ser 1 o 2
);
GO


/* ---------------------------------------------------------------------
   4. PRODUCTO — lo que vende la cafetería
   --------------------------------------------------------------------- */
CREATE TABLE PRODUCTO (
    id_producto  INT IDENTITY(1,1) NOT NULL,         -- número de cada producto; se pone solo
    nombre       NVARCHAR(60)      NOT NULL,         -- nombre que ve el cajero
    categoria    TINYINT           NOT NULL,         -- 1 Desayuno, 2 Almuerzo, 3 Bebida, 4 Merienda, 5 Postre, 6 Combo
    tipo         TINYINT           NOT NULL,         -- 1 = se cocina, 2 = viene empacado, 3 = combo
    precio       DECIMAL(8,2)      NOT NULL,         -- precio en pesos; DECIMAL porque el dinero debe ser exacto
    disponible   INT               NOT NULL          -- cuántas porciones o unidades quedan
        CONSTRAINT DF_PRODUCTO_disponible DEFAULT 0,
    activo       BIT               NOT NULL          -- 1 = está en el menú, 0 = se quitó (no se borra)
        CONSTRAINT DF_PRODUCTO_activo DEFAULT 1,

    CONSTRAINT PK_PRODUCTO PRIMARY KEY (id_producto),
    CONSTRAINT UQ_PRODUCTO_nombre UNIQUE (nombre),                     -- no hay dos productos con el mismo nombre
    CONSTRAINT CK_PRODUCTO_precio CHECK (precio > 0),                  -- un producto no puede costar cero ni menos
    CONSTRAINT CK_PRODUCTO_disponible CHECK (disponible >= 0)          -- lo disponible nunca baja de cero
);
GO


/* ---------------------------------------------------------------------
   4.1 COMBO_DETALLE — qué productos lleva cada combo
       El combo también es una fila de PRODUCTO (tipo 3, categoría 6) con
       su propio precio. Aquí se dice qué productos lo forman y cuántos.
   --------------------------------------------------------------------- */
CREATE TABLE COMBO_DETALLE (
    id_combo     INT  NOT NULL,     -- el combo (un producto de tipo 3)
    id_producto  INT  NOT NULL,     -- un producto que va dentro del combo
    cantidad     INT  NOT NULL,     -- cuántos de ese producto lleva

    CONSTRAINT PK_COMBO_DETALLE PRIMARY KEY (id_combo, id_producto),    -- un producto no se repite dentro del mismo combo
    CONSTRAINT FK_COMBO_DETALLE_COMBO FOREIGN KEY (id_combo)
        REFERENCES PRODUCTO(id_producto),                               -- el combo tiene que existir
    CONSTRAINT FK_COMBO_DETALLE_PRODUCTO FOREIGN KEY (id_producto)
        REFERENCES PRODUCTO(id_producto),                               -- el producto tiene que existir
    CONSTRAINT CK_COMBO_DETALLE_cantidad CHECK (cantidad > 0),          -- lleva por lo menos uno
    CONSTRAINT CK_COMBO_DETALLE_distinto CHECK (id_combo <> id_producto) -- un combo no se lleva a sí mismo
);
GO


/* ---------------------------------------------------------------------
   5. ventas.PEDIDO — cada venta que se hace en la caja
      Es la parte de arriba y de abajo del ticket: fecha, cajero,
      cliente y totales. Los productos van en DETALLE_PEDIDO.
   --------------------------------------------------------------------- */
CREATE TABLE ventas.PEDIDO (
    id_pedido           INT IDENTITY(1,1) NOT NULL,  -- número del pedido; es también el número del ticket
    fecha_hora          DATETIME2         NOT NULL   -- fecha y hora de la venta; se llena sola
        CONSTRAINT DF_PEDIDO_fecha_hora DEFAULT SYSDATETIME(),
    id_usuario          INT               NOT NULL,  -- qué cajero hizo la venta
    tipo_cliente        TINYINT           NOT NULL,  -- 1 Estudiante, 2 Docente o empleado, 3 Visitante
    carnet              VARCHAR(20)       NULL,      -- carnet del estudiante; vacío si no es estudiante
    estado              TINYINT           NOT NULL,  -- 2 Pagado, 3 Entregado, 4 Cancelado
    subtotal            DECIMAL(10,2)     NOT NULL,  -- suma de los productos, antes del descuento
    descuento           DECIMAL(10,2)     NOT NULL   -- descuento del cliente: 10 % estudiante, 5 % docente o empleado
        CONSTRAINT DF_PEDIDO_descuento DEFAULT 0,
    total               AS (subtotal - descuento),   -- columna calculada: SQL Server la saca sola, no se escribe
    monto_recibido      DECIMAL(10,2)     NULL,      -- el dinero que entregó el cliente; vacío si se canceló
    motivo_cancelacion  NVARCHAR(150)     NULL,      -- por qué se canceló; vacío si no se canceló

    CONSTRAINT PK_PEDIDO PRIMARY KEY (id_pedido),
    CONSTRAINT FK_PEDIDO_USUARIO FOREIGN KEY (id_usuario)
        REFERENCES USUARIO(id_usuario),                                -- el cajero tiene que existir en USUARIO
    CONSTRAINT CK_PEDIDO_tipo_cliente CHECK (tipo_cliente BETWEEN 1 AND 3),
    CONSTRAINT CK_PEDIDO_estado CHECK (estado BETWEEN 1 AND 4)
);
GO


/* ---------------------------------------------------------------------
   6. ventas.DETALLE_PEDIDO — los productos de cada pedido
      Cada fila es una línea del ticket: qué producto, cuántos y a qué precio.
      Va aparte porque un pedido puede tener muchos productos.
   --------------------------------------------------------------------- */
CREATE TABLE ventas.DETALLE_PEDIDO (
    id_detalle       INT IDENTITY(1,1) NOT NULL,     -- número de la línea; se pone solo
    id_pedido        INT               NOT NULL,     -- a qué pedido pertenece esta línea
    id_producto      INT               NOT NULL,     -- qué producto se vendió
    cantidad         INT               NOT NULL,     -- cuántas unidades
    precio_unitario  DECIMAL(8,2)      NOT NULL,     -- el precio de ese día; si después sube, el ticket no cambia

    CONSTRAINT PK_DETALLE_PEDIDO PRIMARY KEY (id_detalle),
    CONSTRAINT FK_DETALLE_PEDIDO FOREIGN KEY (id_pedido)
        REFERENCES ventas.PEDIDO(id_pedido),                            -- el pedido tiene que existir
    CONSTRAINT FK_DETALLE_PRODUCTO FOREIGN KEY (id_producto)
        REFERENCES PRODUCTO(id_producto),                               -- el producto tiene que existir
    CONSTRAINT CK_DETALLE_cantidad CHECK (cantidad > 0)                 -- no se vende cero ni menos
);
GO


/* ---------------------------------------------------------------------
   7. ventas.CIERRE — el resumen de ventas al final de cada día
      Lo hace el administrador. El reporte completo se guarda en un .txt.
   --------------------------------------------------------------------- */
CREATE TABLE ventas.CIERRE (
    id_cierre           INT IDENTITY(1,1) NOT NULL,  -- número del cierre; se pone solo
    fecha_cierre        DATE              NOT NULL,  -- el día que se está cerrando
    id_usuario          INT               NOT NULL,  -- qué administrador hizo el cierre
    total_vendido       DECIMAL(12,2)     NOT NULL,  -- todo el dinero vendido ese día
    cantidad_pedidos    INT               NOT NULL,  -- cuántos pedidos se cobraron
    pedidos_cancelados  INT               NOT NULL,  -- cuántos pedidos se cancelaron

    CONSTRAINT PK_CIERRE PRIMARY KEY (id_cierre),
    CONSTRAINT UQ_CIERRE_fecha UNIQUE (fecha_cierre),                  -- solo se puede cerrar una vez cada día
    CONSTRAINT FK_CIERRE_USUARIO FOREIGN KEY (id_usuario)
        REFERENCES USUARIO(id_usuario)                                 -- el administrador tiene que existir en USUARIO
);
GO


/* ---------------------------------------------------------------------
   7.1 ventas.CUADRE — el cierre de turno de cada cajero
       Al terminar su turno, el cajero cuenta el efectivo de sus ventas.
       Se guarda lo que dice el sistema y lo que contó: la diferencia
       dice si hubo sobrante (+) o faltante (-).
   --------------------------------------------------------------------- */
CREATE TABLE ventas.CUADRE (
    id_cuadre         INT IDENTITY(1,1) NOT NULL,  -- número del cuadre; se pone solo
    fecha_hora        DATETIME2         NOT NULL   -- cuándo cerró el turno
        CONSTRAINT DF_CUADRE_fecha_hora DEFAULT SYSDATETIME(),
    id_usuario        INT               NOT NULL,  -- el cajero que cerró su turno
    pedidos           INT               NOT NULL,  -- cuántos pedidos cobró en el turno
    total_sistema     DECIMAL(12,2)     NOT NULL,  -- lo que cobró según el sistema
    efectivo_contado  DECIMAL(12,2)     NOT NULL,  -- lo que el cajero contó en la gaveta
    diferencia        AS (efectivo_contado - total_sistema),   -- columna calculada: + sobrante, - faltante
    nota              NVARCHAR(150)     NULL,      -- explicación si hubo diferencia

    CONSTRAINT PK_CUADRE PRIMARY KEY (id_cuadre),
    CONSTRAINT FK_CUADRE_USUARIO FOREIGN KEY (id_usuario)
        REFERENCES USUARIO(id_usuario),                                -- el cajero tiene que existir en USUARIO
    CONSTRAINT CK_CUADRE_efectivo CHECK (efectivo_contado >= 0)        -- no se puede contar dinero negativo
);
GO


/* ---------------------------------------------------------------------
   8. Datos con los que arranca el sistema
   --------------------------------------------------------------------- */

-- Los dos usuarios iniciales.
-- HASHBYTES convierte la clave en su código SHA-256, que es lo que se guarda.
-- La clave va sin la N delante a propósito: así el código sale igual
-- al que calcula el programa en C# cuando el usuario inicia sesión.
INSERT INTO USUARIO (nombre_completo, nombre_usuario, contrasena_hash, rol)
VALUES
    (N'Frankeny Castillo', 'frankeny', CONVERT(CHAR(64), HASHBYTES('SHA2_256', '010203'), 2), 1),     -- Administrador, clave 010203
    (N'Cajero de Prueba',  'cajero1',  CONVERT(CHAR(64), HASHBYTES('SHA2_256', 'cajero2026'), 2), 2); -- Cajero, clave cajero2026
GO

-- El menú de ejemplo (precios en pesos dominicanos).
-- El Locrio de pollo arranca agotado (0) para probar que no se deja vender,
-- y el Flan arranca con solo 3 porciones para probar el aviso de "quedan pocas".
INSERT INTO PRODUCTO (nombre, categoria, tipo, precio, disponible)
VALUES
    (N'Mangú con los tres golpes',              1, 1, 225.00, 25),
    (N'Sándwich de jamón y queso',              1, 1, 150.00, 30),
    (N'Pollo guisado con arroz y habichuelas',  2, 1, 275.00, 40),
    (N'Pica pollo con tostones',                2, 1, 250.00, 30),
    (N'Locrio de pollo',                        2, 1, 225.00,  0),
    (N'Jugo natural de chinola',                3, 1,  75.00, 40),
    (N'Refresco 20 oz',                         3, 2,  60.00, 48),
    (N'Agua 16 oz',                             3, 2,  30.00, 60),
    (N'Empanada de pollo',                      4, 1,  60.00, 35),
    (N'Galletas surtidas (paquete)',            4, 2,  40.00, 50),
    (N'Flan de vainilla',                       5, 1,  90.00,  3);
GO

-- Tres combos de ejemplo. Primero se crean como productos (tipo 3, categoría 6)
-- con disponible en 0, porque el combo no tiene porciones propias: usa las
-- de sus productos. Como la base se crea desde cero, quedan con los números 12, 13 y 14.
INSERT INTO PRODUCTO (nombre, categoria, tipo, precio, disponible)
VALUES
    (N'Combo desayuno',  6, 3, 270.00, 0),     -- 12
    (N'Combo almuerzo',  6, 3, 300.00, 0),     -- 13
    (N'Combo merienda',  6, 3, 135.00, 0);     -- 14
GO

-- Qué lleva cada combo (entre paréntesis, lo que costaría por separado)
INSERT INTO COMBO_DETALLE (id_combo, id_producto, cantidad)
VALUES
    (12, 1, 1), (12, 6, 1),     -- mangú + jugo de chinola        (RD$ 300 → ahorra 30)
    (13, 3, 1), (13, 7, 1),     -- pollo guisado + refresco 20 oz (RD$ 335 → ahorra 35)
    (14, 9, 1), (14, 11, 1);    -- empanada + flan de vainilla    (RD$ 150 → ahorra 15)
GO

