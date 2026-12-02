using Microsoft.Data.SqlClient;

namespace CapaDatos;

// TODO: Encapsulación - Atributos privados con propiedades públicas; representa una fila de COMBO_DETALLE
// TODO: Arquitectura en capas - Entidad (modelo) de CapaDatos
public class _ComboDetalle
{
    private int idCombo;
    private int idProducto;
    private int cantidad;

    public int IdCombo { get => idCombo; set => idCombo = value; }
    public int IdProducto { get => idProducto; set => idProducto = value; }
    public int Cantidad { get => cantidad; set => cantidad = value; }

    public _ComboDetalle() { }

    public _ComboDetalle(int idCombo, int idProducto, int cantidad)
    {
        this.idCombo = idCombo;
        this.idProducto = idProducto;
        this.cantidad = cantidad;
    }
}

// TODO: Arquitectura en capas - Clase de CapaDatos; habla con COMBO_DETALLE y con la fila del combo en PRODUCTO
public class ComboCD
{
    // Trae lo que lleva cada combo (todas las filas de COMBO_DETALLE)
    // TODO: Llamadas asíncronas - Consulta la base sin congelar la ventana
    public async Task<List<_ComboDetalle>> ObtenerTodosAsync()
    {
        var lista = new List<_ComboDetalle>();
        using var con = await Conexion.ObtenerConexionAsync();
        using var cmd = new SqlCommand(
            "SELECT id_combo, id_producto, cantidad FROM COMBO_DETALLE", con);
        using var reader = await cmd.ExecuteReaderAsync();
        while (await reader.ReadAsync())
            lista.Add(new _ComboDetalle(reader.GetInt32(0), reader.GetInt32(1), reader.GetInt32(2)));
        return lista;
    }

    // Guarda el combo (su fila en PRODUCTO) y los productos que lleva; devuelve el número del combo
    // TODO: Transacciones - Se guarda todo junto: si falla una parte, se deshace todo (no queda un combo a medias)
    public async Task<int> GuardarAsync(_Producto combo, List<_ComboDetalle> componentes)
    {
        using var con = await Conexion.ObtenerConexionAsync();
        using var tran = (SqlTransaction)await con.BeginTransactionAsync();
        try
        {
            int idCombo = combo.IdProducto;

            if (idCombo == 0)
            {
                // Combo nuevo: se crea su fila en PRODUCTO y OUTPUT devuelve el número que le tocó
                using var cmd = new SqlCommand(
                    @"INSERT INTO PRODUCTO (nombre, categoria, tipo, precio, disponible, activo)
                      OUTPUT INSERTED.id_producto
                      VALUES (@nombre, @categoria, @tipo, @precio, 0, @activo)", con, tran);
                cmd.Parameters.AddWithValue("@nombre", combo.Nombre);
                cmd.Parameters.AddWithValue("@categoria", combo.Categoria);
                cmd.Parameters.AddWithValue("@tipo", combo.Tipo);
                cmd.Parameters.AddWithValue("@precio", combo.Precio);
                cmd.Parameters.AddWithValue("@activo", combo.Activo);
                idCombo = Convert.ToInt32(await cmd.ExecuteScalarAsync());
            }
            else
            {
                // Combo que ya existe: se actualizan sus datos y se borra lo que llevaba para volverlo a escribir
                using var cmd = new SqlCommand(
                    @"UPDATE PRODUCTO SET nombre = @nombre, precio = @precio, activo = @activo
                      WHERE id_producto = @id;
                      DELETE FROM COMBO_DETALLE WHERE id_combo = @id;", con, tran);
                cmd.Parameters.AddWithValue("@nombre", combo.Nombre);
                cmd.Parameters.AddWithValue("@precio", combo.Precio);
                cmd.Parameters.AddWithValue("@activo", combo.Activo);
                cmd.Parameters.AddWithValue("@id", idCombo);
                await cmd.ExecuteNonQueryAsync();
            }

            // Se escriben los productos que lleva el combo
            foreach (_ComboDetalle c in componentes)
            {
                using var cmd = new SqlCommand(
                    @"INSERT INTO COMBO_DETALLE (id_combo, id_producto, cantidad)
                      VALUES (@combo, @producto, @cantidad)", con, tran);
                cmd.Parameters.AddWithValue("@combo", idCombo);
                cmd.Parameters.AddWithValue("@producto", c.IdProducto);
                cmd.Parameters.AddWithValue("@cantidad", c.Cantidad);
                await cmd.ExecuteNonQueryAsync();
            }

            await tran.CommitAsync();      // todo salió bien: se confirma
            return idCombo;
        }
        catch
        {
            await tran.RollbackAsync();    // algo falló: se deshace todo
            throw;                         // y se avisa a CapaNegocios
        }
    }
}