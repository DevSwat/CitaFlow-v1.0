
namespace NEGOCIOS
{
    public static class SesionActual
    {
        public static int UsuarioID { get; set; }
        public static string NombreCompleto { get; set; }
        public static string NombreUsuario { get; set; }
        public static string Rol { get; set; }

        public static void Cerrar()
        {
            UsuarioID = 0;
            NombreCompleto = null;
            NombreUsuario = null;
            Rol = null;
        }
    }
}