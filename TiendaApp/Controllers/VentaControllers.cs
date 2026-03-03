using System;
using System.Data.SqlClient;
using TiendaApp.Data;
using TiendaApp.Models;

namespace TiendaApp.Controllers
{
    public class VentaController
    {
        public void RegistrarVenta(Venta venta)
        {
            using (SqlConnection conn = DbContext.Instance.GetConnection())
            {
                conn.Open();
                SqlTransaction tran = conn.BeginTransaction();

                try
                {
                    // 1️⃣ Insertar Cabecera de Venta
                    string sqlVenta = @"INSERT INTO Ventas (ClienteId, Total)
                                        OUTPUT INSERTED.Id
                                        VALUES (@c, @t)";

                    SqlCommand cmdVenta = new SqlCommand(sqlVenta, conn, tran);
                    cmdVenta.Parameters.AddWithValue("@c", venta.ClienteId);
                    cmdVenta.Parameters.AddWithValue("@t", venta.Total);

                    int ventaId = (int)cmdVenta.ExecuteScalar();

                    // 2️⃣ Insertar Detalles y actualizar stock
                    foreach (var detalle in venta.Detalles)
                    {
                        // Insertar detalle
                        string sqlDetalle = @"INSERT INTO DetalleVentas 
                                            (VentaId, ArticuloId, Cantidad, Subtotal)
                                            VALUES (@v, @a, @can, @s)";

                        SqlCommand cmdDetalle = new SqlCommand(sqlDetalle, conn, tran);
                        cmdDetalle.Parameters.AddWithValue("@v", ventaId);
                        cmdDetalle.Parameters.AddWithValue("@a", detalle.ArticuloId);
                        cmdDetalle.Parameters.AddWithValue("@can", detalle.Cantidad);
                        cmdDetalle.Parameters.AddWithValue("@s", detalle.Subtotal);
                        cmdDetalle.ExecuteNonQuery();

                        // Actualizar stock
                        string sqlStock = @"UPDATE Articulos 
                                            SET Stock = Stock - @can 
                                            WHERE Id = @a";

                        SqlCommand cmdStock = new SqlCommand(sqlStock, conn, tran);
                        cmdStock.Parameters.AddWithValue("@can", detalle.Cantidad);
                        cmdStock.Parameters.AddWithValue("@a", detalle.ArticuloId);
                        cmdStock.ExecuteNonQuery();
                    }

                    // 3️⃣ Confirmar transacción
                    tran.Commit();
                }
                catch (Exception)
                {
                    // Si algo falla, deshacer todo
                    tran.Rollback();
                    throw;
                }
            }
            
        }
    public List<Venta> ObtenerVentas()
{
    List<Venta> lista = new List<Venta>();

    using (SqlConnection conn = DbContext.Instance.GetConnection())
    {
        conn.Open();

        string sql = @"SELECT v.Id, v.Fecha, v.Total, 
                       c.Nombre AS ClienteNombre
                       FROM Ventas v
                       INNER JOIN Clientes c ON v.ClienteId = c.Id
                       ORDER BY v.Fecha DESC";

        SqlCommand cmd = new SqlCommand(sql, conn);
        SqlDataReader reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            lista.Add(new Venta
            {
                Id = (int)reader["Id"],
                Fecha = (DateTime)reader["Fecha"],
                Total = (decimal)reader["Total"],
                ClienteNombre = reader["ClienteNombre"].ToString()
            });
        }
    }

    return lista;
}

public List<DetalleVenta> ObtenerDetalleVenta(int ventaId)
{
    List<DetalleVenta> lista = new List<DetalleVenta>();

    using (SqlConnection conn = DbContext.Instance.GetConnection())
    {
        conn.Open();

        string sql = @"SELECT dv.ArticuloId, a.Nombre AS ArticuloNombre,
                       dv.Cantidad, dv.Subtotal
                       FROM DetalleVentas dv
                       INNER JOIN Articulos a ON dv.ArticuloId = a.Id
                       WHERE dv.VentaId = @id";

        SqlCommand cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", ventaId);

        SqlDataReader reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            lista.Add(new DetalleVenta
            {
                ArticuloId = (int)reader["ArticuloId"],
                ArticuloNombre = reader["ArticuloNombre"].ToString(),
                Cantidad = (int)reader["Cantidad"],
                Subtotal = (decimal)reader["Subtotal"]
            });
        }
    }

    return lista;
}
    }
}