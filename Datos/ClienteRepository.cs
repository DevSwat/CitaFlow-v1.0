using DATOS;
using System;
using System.Data;
using System.Data.SqlClient;

namespace Datos
{
    public class ClienteRepository
    {
        private readonly Conexion _conexion = new Conexion();

        public DataTable ListarClientes()
        {
            DataTable dt = new DataTable();
            using (var conn = _conexion.ObtenerConexion())
            {
                string query = "SELECT ClienteID, Nombre, Telefono, Correo FROM Clientes ORDER BY Nombre ASC";
                using (var adapter = new SqlDataAdapter(query, conn))
                {
                    adapter.Fill(dt);
                }
            }
            return dt;
        }

        public bool ExisteTelefono(string telefono)
        {
            using (var conn = _conexion.ObtenerConexion())
            {
                conn.Open();
                string query = "SELECT COUNT(1) FROM Clientes WHERE Telefono = @Telefono";
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Telefono", telefono.Trim());
                    return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                }
            }
        }

        public bool InsertarCliente(string nombre, string telefono, string correo)
        {
            using (var conn = _conexion.ObtenerConexion())
            {
                conn.Open();
                string query = "INSERT INTO Clientes (Nombre, Telefono, Correo) VALUES (@Nombre, @Telefono, @Correo)";
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Nombre", nombre.Trim());
                    cmd.Parameters.AddWithValue("@Telefono", telefono.Trim());
                    cmd.Parameters.AddWithValue("@Correo", string.IsNullOrWhiteSpace(correo) ? (object)DBNull.Value : correo.Trim());
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
    }
}