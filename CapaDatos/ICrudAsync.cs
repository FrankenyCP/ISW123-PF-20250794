namespace CapaDatos;

// TODO: Interfaces y genéricos - Interfaz propia y genérica: cualquier clase de datos que la use queda OBLIGADA a tener estas 4 operaciones
// TODO: Arquitectura en capas - Pertenece a CapaDatos; la cumplen UsuarioCD, ProductoCD, etc.
public interface ICrudAsync<T>
{
    // Trae todos los registros de la tabla
    Task<List<T>> ObtenerTodosAsync();

    // Guarda un registro nuevo; devuelve true si se guardó
    Task<bool> InsertarAsync(T entidad);

    // Cambia un registro que ya existe; devuelve true si se cambió
    Task<bool> EditarAsync(T entidad);

    // Quita un registro por su número; devuelve true si se quitó
    Task<bool> EliminarAsync(int id);
}
