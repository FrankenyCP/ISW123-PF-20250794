# Bitácora

## 2026-12-01 · 45 min
- Hice: creé la solución CafeteriaUniversitaria con 3 proyectos (CapaDatos, CapaNegocios, CapaPresentacion) en .NET 10, agregué las referencias entre capas y publiqué el repositorio en GitHub.
- Problema: creé un proyecto de Windows Forms de más y Visual Studio no me dejaba quitarlo de la solución (la opción Delete salía desactivada).
- Cómo lo resolví: cerré Visual Studio, quité la línea de ese proyecto en el archivo CafeteriaUniversitaria.slnx con el Bloc de notas y borré su carpeta.
- Commit: "Add project files." y "Agregar bitácora"

## 2026-12-01 · 2 h 30 min
- Hice: diseñé la base de datos CAFETERIAUNIVERSITARIA en SQL Server (5 tablas, esquema ventas, columnas calculadas y datos de prueba), creé la clase Conexion con async/await, la pantalla de carga que prueba la conexión y el formulario de inicio de sesión con el logo de la UCE. El login valida el usuario contra la base de datos comparando la contraseña con hash SHA-256 y bloquea la caja 1 minuto tras 3 intentos fallidos.
- Problema: al ejecutar el script de la base de datos por partes salía el error "Incorrect syntax near the keyword 'TABLE'", y después Visual Studio no compilaba porque una ventana vieja del programa seguía abierta y bloqueaba el archivo .exe.
- Cómo lo resolví: ejecuté el script completo de una vez (empieza borrando y creando la base desde cero) y cerré el proceso viejo desde el Administrador de tareas antes de volver a compilar.
- Commit: "Agregar script de la base de datos", "Hice la Clase Conexion y agregué la cadena de conexion luego de instalar el paquete Microsoft.Data.SqlClient", "Hice el Formulario del login y el formulario de la pantalla de carga" y "validación del login con SQL Server"
