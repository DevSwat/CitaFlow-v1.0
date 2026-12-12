using Datos;
using System;
using System.Data;

namespace NEGOCIOS
{
    public class CitaService
    {
        private readonly CitaRepository _repo = new CitaRepository();

        public decimal CalcularAnticipo(decimal precioTotal)
        {
            return Math.Round(precioTotal * 0.30m, 2);
        }

        public string RegistrarCitaConPago(int clienteId, int servicioId, int estilistaId, DateTime fechaInicio, int duracionMin,
                                           decimal precioTotal, string metodoPago, decimal montoRecibido, string referenciaPago)
        {
            if (fechaInicio < DateTime.Now)
                return "No se puede agendar una cita en una fecha u hora que ya pasó.";

            if (estilistaId <= 0)
                return "Debes seleccionar una estilista disponible.";

            decimal anticipoRequerido = CalcularAnticipo(precioTotal);

            if (montoRecibido < anticipoRequerido)
                return $"El monto recibido (${montoRecibido:N2}) es menor al 30% de anticipo requerido (${anticipoRequerido:N2}).";

            if (metodoPago != "Efectivo" && string.IsNullOrWhiteSpace(referenciaPago))
                return $"Debes ingresar el número de aprobación o referencia para pagos con {metodoPago}.";

            DateTime fechaFin = fechaInicio.AddMinutes(duracionMin);

            // Verifica choque únicamente en la agenda de la estilista seleccionada
            if (_repo.ExisteChoqueHorario(estilistaId, fechaInicio, fechaFin))
                return "Choque de horario: la estilista seleccionada ya tiene una cita activa en ese rango de tiempo.";

            bool guardado = _repo.InsertarCita(clienteId, servicioId, estilistaId, fechaInicio, fechaFin,
                                               precioTotal, anticipoRequerido, metodoPago, referenciaPago);

            return guardado ? "OK" : "No se pudo guardar la cita y el pago en la base de datos.";
        }

        public DataTable ObtenerAgendaDiaria(DateTime fecha, string buscarCliente, string estado)
        {
            return _repo.ObtenerAgendaDiaria(fecha, buscarCliente, estado);
        }

        public DataRow ObtenerResumenKPI(DateTime fecha)
        {
            return _repo.ObtenerResumenKPI(fecha);
        }

        public bool CambiarEstadoCita(int citaId, string nuevoEstado)
        {
            return _repo.CambiarEstadoCita(citaId, nuevoEstado);
        }

        public DataTable ListarServicios()
        {
            return _repo.ListarServicios();
        }

        public DataTable ListarEstilistas()
        {
            return _repo.ListarEstilistas();
        }
    }
}