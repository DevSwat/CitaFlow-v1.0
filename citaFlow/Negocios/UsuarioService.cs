using Datos;
using System;
using System.Data;
using System.Security.Cryptography;
using System.Text;

namespace NEGOCIOS
{
    public class UsuarioService
    {
        private readonly UsuarioRepository _repo = new UsuarioRepository();

        public string IniciarSesion(string usuario, string clave)
        {
            if (string.IsNullOrWhiteSpace(usuario) || string.IsNullOrWhiteSpace(clave))
                return "Debes ingresar tu usuario y contraseña.";

            string hash = GenerarSha256(clave.Trim());
            DataRow row = _repo.ValidarCredenciales(usuario.Trim(), hash);

            if (row == null)
                return "Usuario o contraseña incorrectos, o la cuenta está inactiva.";

            SesionActual.UsuarioID = Convert.ToInt32(row["UsuarioID"]);
            SesionActual.NombreCompleto = row["NombreCompleto"].ToString();
            SesionActual.NombreUsuario = row["NombreUsuario"].ToString();
            SesionActual.Rol = row["Rol"].ToString();

            return "OK";
        }

        private string GenerarSha256(string texto)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(texto));
                StringBuilder sb = new StringBuilder();
                foreach (byte b in bytes)
                    sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }
    }
}