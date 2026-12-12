using DATOS;
using System.Data;
using System.Data.SqlClient;

namespace Datos
{
    public class UsuarioRepository
    {
        private readonly Conexion _conexion = new Conexion();

        public DataRow ValidarCredenciales(string usuario, string claveHash)
        {
            DataTable dt = new DataTable();
            using (var conn = _conexion.ObtenerConexion())
            {
                conn.Open();
                string query = @"
                    SELECT UsuarioID, NombreCompleto, NombreUsuario, Rol
                    FROM Usuarios
                    WHERE NombreUsuario = @Usuario
                      AND ClaveHash = @ClaveHash
                      AND Activo = 1";

                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Usuario", usuario);
                    cmd.Parameters.AddWithValue("@ClaveHash", claveHash);

                    using (var adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }
            return dt.Rows.Count > 0 ? dt.Rows[0] : null;
        }
    }
}