using Microsoft.Data.SqlClient;

namespace CapaDatos;

// TODO: Encapsulación - Atributos privados con propiedades públicas; representa una fila de la tabla USUARIO
// TODO: Arquitectura en capas - Entidad (modelo) de CapaDatos
public class _Usuario
{
    private int idUsuario;
    private string nombreCompleto;
    private string nombreUsuario;
    private string contrasenaHash;
    private int rol;
    private bool activo;
    private bool debeCambiarClave;

    public int IdUsuario { get => idUsuario; set => idUsuario = value; }
    public string NombreCompleto { get => nombreCompleto; set => nombreCompleto = value; }
    public string NombreUsuario { get => nombreUsuario; set => nombreUsuario = value; }
    public string ContrasenaHash { get => contrasenaHash; set => contrasenaHash = value; }
    public int Rol { get => rol; set => rol = value; }
    public bool Activo { get => activo; set => activo = value; }
    public bool DebeCambiarClave { get => debeCambiarClave; set => debeCambiarClave = value; }   // clave temporal

    // Constructor vacío: deja los textos vacíos para evitar valores null
    public _Usuario()
    {
        this.nombreCompleto = string.Empty;
        this.nombreUsuario = string.Empty;
        this.contrasenaHash = string.Empty;
        this.activo = true;
    }

    // Constructor con todos los datos: se usa al leer una fila de la base de datos
    public _Usuario(int idUsuario, string nombreCompleto, string nombreUsuario, string contrasenaHash, int rol, bool activo,
                    bool debeCambiarClave = false)
    {
        this.idUsuario = idUsuario;
        this.nombreCompleto = nombreCompleto;
        this.nombreUsuario = nombreUsuario;
        this.contrasenaHash = contrasenaHash;
        this.rol = rol;
        this.activo = activo;
        this.debeCambiarClave = debeCambiarClave;
    }
}

// TODO: Arquitectura en capas - Clase de CapaDatos; solo habla con la tabla USUARIO, sin reglas de negocio
// TODO: Interfaces y genéricos - Cumple la interfaz ICrudAsync<_Usuario>
public class UsuarioCD : ICrudAsync<_Usuario>
{
    private const string Columnas =
        "id_usuario, nombre_completo, nombre_usuario, contrasena_hash, rol, activo, debe_cambiar_clave";

    // TODO: Login - Busca un usuario por lo que escribió en el login; si no existe devuelve null
    // TODO: Llamadas asíncronas - Consulta la base sin congelar la ventana
    public async Task<_Usuario?> BuscarPorNombreUsuarioAsync(string nombreUsuario)
    {
        using var con = await Conexion.ObtenerConexionAsync();
        using var cmd = new SqlCommand(
            $"SELECT {Columnas} FROM USUARIO WHERE nombre_usuario = @usuario", con);
        cmd.Parameters.AddWithValue("@usuario", nombreUsuario);   // parámetro: evita inyección SQL

        using var reader = await cmd.ExecuteReaderAsync();
        if (await reader.ReadAsync())
            return LeerUsuario(reader);

        return null;
    }

    // Trae todos los usuarios (para la pantalla de Usuarios)
    public async Task<List<_Usuario>> ObtenerTodosAsync()
    {
        var lista = new List<_Usuario>();
        using var con = await Conexion.ObtenerConexionAsync();
        using var cmd = new SqlCommand(
            $"SELECT {Columnas} FROM USUARIO ORDER BY nombre_completo", con);
        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
            lista.Add(LeerUsuario(reader));
        return lista;
    }

    // Guarda un usuario nuevo (la contraseña ya llega convertida en hash desde CapaNegocios)
    public async Task<bool> InsertarAsync(_Usuario u)
    {
        using var con = await Conexion.ObtenerConexionAsync();
        using var cmd = new SqlCommand(
            @"INSERT INTO USUARIO (nombre_completo, nombre_usuario, contrasena_hash, rol, activo, debe_cambiar_clave)
              VALUES (@nombre, @usuario, @hash, @rol, @activo, @cambiar)", con);
        cmd.Parameters.AddWithValue("@nombre", u.NombreCompleto);
        cmd.Parameters.AddWithValue("@usuario", u.NombreUsuario);
        cmd.Parameters.AddWithValue("@hash", u.ContrasenaHash);
        cmd.Parameters.AddWithValue("@rol", u.Rol);
        cmd.Parameters.AddWithValue("@activo", u.Activo);
        cmd.Parameters.AddWithValue("@cambiar", u.DebeCambiarClave);
        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    // Cambia nombre, usuario, rol y si está activo (la contraseña se cambia aparte)
    public async Task<bool> EditarAsync(_Usuario u)
    {
        using var con = await Conexion.ObtenerConexionAsync();
        using var cmd = new SqlCommand(
            @"UPDATE USUARIO SET nombre_completo = @nombre, nombre_usuario = @usuario,
                     rol = @rol, activo = @activo
              WHERE id_usuario = @id", con);
        cmd.Parameters.AddWithValue("@nombre", u.NombreCompleto);
        cmd.Parameters.AddWithValue("@usuario", u.NombreUsuario);
        cmd.Parameters.AddWithValue("@rol", u.Rol);
        cmd.Parameters.AddWithValue("@activo", u.Activo);
        cmd.Parameters.AddWithValue("@id", u.IdUsuario);
        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    // Cambia solo la contraseña (ya llega convertida en hash desde CapaNegocios)
    // debeCambiar = true cuando la pone el administrador (es temporal); false cuando la pone el mismo usuario
    public async Task<bool> CambiarContrasenaAsync(int id, string contrasenaHash, bool debeCambiar)
    {
        using var con = await Conexion.ObtenerConexionAsync();
        using var cmd = new SqlCommand(
            "UPDATE USUARIO SET contrasena_hash = @hash, debe_cambiar_clave = @cambiar WHERE id_usuario = @id", con);
        cmd.Parameters.AddWithValue("@hash", contrasenaHash);
        cmd.Parameters.AddWithValue("@cambiar", debeCambiar);
        cmd.Parameters.AddWithValue("@id", id);
        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    // "Eliminar" un usuario es desactivarlo: no se borra porque sus ventas deben seguir diciendo quién las hizo
    public async Task<bool> EliminarAsync(int id)
    {
        using var con = await Conexion.ObtenerConexionAsync();
        using var cmd = new SqlCommand(
            "UPDATE USUARIO SET activo = 0 WHERE id_usuario = @id", con);
        cmd.Parameters.AddWithValue("@id", id);
        return await cmd.ExecuteNonQueryAsync() > 0;
    }

    // Convierte una fila de la consulta en un objeto _Usuario (así no se repite en cada método)
    private static _Usuario LeerUsuario(SqlDataReader reader)
    {
        return new _Usuario(
            reader.GetInt32(0),
            reader.GetString(1),
            reader.GetString(2),
            reader.GetString(3),
            reader.GetByte(4),        // rol es TINYINT en SQL Server → byte en C#
            reader.GetBoolean(5),
            reader.GetBoolean(6));    // debe_cambiar_clave
    }
}
