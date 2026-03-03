using System.Collections.Generic;
using System.Data.SqlClient;
using TiendaApp.Data;
using TiendaApp.Models;

namespace TiendaApp.Controllers
{
    public class ArticuloController
    {
        public void Crear(Articulo articulo)
        {
            using (SqlConnection conn = DbContext.Instance.GetConnection())
            {
                conn.Open();

                string sql = "INSERT INTO Articulos (Nombre, Precio, Stock) VALUES (@n, @p, @s)";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@n", articulo.Nombre);
                cmd.Parameters.AddWithValue("@p", articulo.Precio);
                cmd.Parameters.AddWithValue("@s", articulo.Stock);

                cmd.ExecuteNonQuery();
            }
        }

        public List<Articulo> ObtenerTodos()
        {
            List<Articulo> lista = new List<Articulo>();

            using (SqlConnection conn = DbContext.Instance.GetConnection())
            {
                conn.Open();

                string sql = "SELECT * FROM Articulos";
                SqlCommand cmd = new SqlCommand(sql, conn);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    lista.Add(new Articulo
                    {
                        Id = (int)reader["Id"],
                        Nombre = reader["Nombre"].ToString(),
                        Precio = (decimal)reader["Precio"],
                        Stock = (int)reader["Stock"]
                    });
                }
            }

            return lista;
        }

        public void Actualizar(Articulo articulo)
        {
            using (SqlConnection conn = DbContext.Instance.GetConnection())
            {
                conn.Open();

                string sql = "UPDATE Articulos SET Nombre=@n, Precio=@p, Stock=@s WHERE Id=@id";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@n", articulo.Nombre);
                cmd.Parameters.AddWithValue("@p", articulo.Precio);
                cmd.Parameters.AddWithValue("@s", articulo.Stock);
                cmd.Parameters.AddWithValue("@id", articulo.Id);

                cmd.ExecuteNonQuery();
            }
        }

        public void Eliminar(int id)
        {
            using (SqlConnection conn = DbContext.Instance.GetConnection())
            {
                conn.Open();

                string sql = "DELETE FROM Articulos WHERE Id=@id";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", id);

                cmd.ExecuteNonQuery();
            }
        }
    }
}