using Datos;
using System.Data;

namespace NEGOCIOS
{
    public class ClienteService
    {
        private readonly ClienteRepository _repo = new ClienteRepository();

        public DataTable ListarClientes()
        {
            return _repo.ListarClientes();
        }

        public string RegistrarCliente(string nombre, string telefono, string correo)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                return "El nombre de la clienta es obligatorio.";

            if (string.IsNullOrWhiteSpace(telefono))
                return "El teléfono de contacto es obligatorio.";

            if (_repo.ExisteTelefono(telefono))
                return "Ya existe una clienta registrada con ese número de teléfono.";

            bool guardado = _repo.InsertarCliente(nombre, telefono, correo);
            return guardado ? "OK" : "No se pudo guardar el cliente en la base de datos.";
        }
    }
}