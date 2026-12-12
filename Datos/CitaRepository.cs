using DATOS;
using System;
using System.Data;
using System.Data.SqlClient;

namespace Datos
{
    public class CitaRepository
    {
        private readonly Conexion _conexion = new Conexion();

        // 1. Obtiene las citas filtradas incluyendo la estilista asignada
        public DataTable ObtenerAgendaDiaria(DateTime fecha, string buscarCliente, string estado)
        {
            DataTable dt = new DataTable();
            using (var conn = _conexion.ObtenerConexion())
            {
                conn.Open();
                string query = @"
                    SELECT 
                        c.CitaID,
                        FORMAT(c.FechaInicio, 'dd/MM/yyyy') AS FECHA,
                        FORMAT(c.FechaInicio, 'hh:mm tt') AS HORA,
                        cl.Nombre AS CLIENTE,
                        cl.Telefono AS TELEFONO,
                        s.NombreServicio AS SERVICIO,
                        e.Nombre AS ESTILISTA,
                        CAST(s.DuracionMin AS VARCHAR) + ' min' AS DURACION,
                        c.PrecioTotal AS PRECIO_TOTAL,
                        c.MontoAnticipo AS ANTICIPO,
                        c.MetodoPago AS METODO_PAGO,
                        ISNULL(c.ReferenciaPago, 'N/A') AS REFERENCIA,
                        c.Estado AS ESTADO
                    FROM Citas c
                    INNER JOIN Clientes cl ON c.ClienteID = cl.ClienteID
                    INNER JOIN Servicios s ON c.ServicioID = s.ServicioID
                    INNER JOIN Estilistas e ON c.EstilistaID = e.EstilistaID
                    WHERE CAST(c.FechaInicio AS DATE) = @Fecha
                      AND (@Buscar = '' OR cl.Nombre LIKE '%' + @Buscar + '%')
                      AND (@Estado = 'Ver todas las Citas' OR c.Estado = @Estado)
                    ORDER BY c.FechaInicio ASC";

                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Fecha", fecha.Date);
                    cmd.Parameters.AddWithValue("@Buscar", buscarCliente ?? "");
                    cmd.Parameters.AddWithValue("@Estado", string.IsNullOrEmpty(estado) ? "Ver todas las Citas" : estado);

                    using (var adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }
            return dt;
        }

        // 2. Calcula los 4 indicadores KPI de la fecha seleccionada
        public DataRow ObtenerResumenKPI(DateTime fecha)
        {
            DataTable dt = new DataTable();
            using (var conn = _conexion.ObtenerConexion())
            {
                conn.Open();
                string query = @"
                    SELECT 
                        COUNT(*) AS TotalCitas,
                        ISNULL(SUM(CASE WHEN c.Estado = 'Pendiente' THEN 1 ELSE 0 END), 0) AS Pendientes,
                        ISNULL(SUM(CASE WHEN c.Estado <> 'Cancelada' THEN c.MontoAnticipo ELSE 0 END), 0) AS TotalAnticipos,
                        ISNULL(SUM(CASE WHEN c.Estado <> 'Cancelada' THEN c.PrecioTotal ELSE 0 END), 0) AS VentasEstimadas
                    FROM Citas c
                    WHERE CAST(c.FechaInicio AS DATE) = @Fecha";

                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Fecha", fecha.Date);
                    using (var adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }
            return dt.Rows[0];
        }

        // 3. Verifica si la estilista elegida tiene choque de horario en ese rango
        public bool ExisteChoqueHorario(int estilistaId, DateTime fechaInicio, DateTime fechaFin, int? citaIdExcluir = null)
        {
            using (var conn = _conexion.ObtenerConexion())
            {
                conn.Open();
                string query = @"
                    SELECT COUNT(1)
                    FROM Citas
                    WHERE EstilistaID = @EstilistaID
                      AND Estado <> 'Cancelada'
                      AND @Inicio < FechaFin
                      AND @Fin > FechaInicio";

                if (citaIdExcluir.HasValue)
                    query += " AND CitaID <> @CitaID";

                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@EstilistaID", estilistaId);
                    cmd.Parameters.AddWithValue("@Inicio", fechaInicio);
                    cmd.Parameters.AddWithValue("@Fin", fechaFin);
                    if (citaIdExcluir.HasValue)
                        cmd.Parameters.AddWithValue("@CitaID", citaIdExcluir.Value);

                    return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                }
            }
        }

        // 4. Inserta la cita asignando la estilista y el cobro del 30%
        public bool InsertarCita(int clienteId, int servicioId, int estilistaId, DateTime fechaInicio, DateTime fechaFin,
                                 decimal precioTotal, decimal montoAnticipo, string metodoPago, string referenciaPago)
        {
            using (var conn = _conexion.ObtenerConexion())
            {
                conn.Open();
                string query = @"
                    INSERT INTO Citas (ClienteID, ServicioID, EstilistaID, FechaInicio, FechaFin, PrecioTotal, MontoAnticipo, MetodoPago, ReferenciaPago, Estado)
                    VALUES (@ClienteID, @ServicioID, @EstilistaID, @FechaInicio, @FechaFin, @PrecioTotal, @MontoAnticipo, @MetodoPago, @ReferenciaPago, 'Pendiente')";

                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ClienteID", clienteId);
                    cmd.Parameters.AddWithValue("@ServicioID", servicioId);
                    cmd.Parameters.AddWithValue("@EstilistaID", estilistaId);
                    cmd.Parameters.AddWithValue("@FechaInicio", fechaInicio);
                    cmd.Parameters.AddWithValue("@FechaFin", fechaFin);
                    cmd.Parameters.AddWithValue("@PrecioTotal", precioTotal);
                    cmd.Parameters.AddWithValue("@MontoAnticipo", montoAnticipo);
                    cmd.Parameters.AddWithValue("@MetodoPago", metodoPago);
                    cmd.Parameters.AddWithValue("@ReferenciaPago", string.IsNullOrWhiteSpace(referenciaPago) ? (object)DBNull.Value : referenciaPago.Trim());

                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        // 5. Cambia el estado de una cita
        public bool CambiarEstadoCita(int citaId, string nuevoEstado)
        {
            using (var conn = _conexion.ObtenerConexion())
            {
                conn.Open();
                string query = "UPDATE Citas SET Estado = @Estado WHERE CitaID = @CitaID";
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@CitaID", citaId);
                    cmd.Parameters.AddWithValue("@Estado", nuevoEstado);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        // 6. Lista los servicios disponibles
        public DataTable ListarServicios()
        {
            DataTable dt = new DataTable();
            using (var conn = _conexion.ObtenerConexion())
            {
                string query = "SELECT ServicioID, NombreServicio, Precio, DuracionMin FROM Servicios ORDER BY NombreServicio";
                using (var adapter = new SqlDataAdapter(query, conn))
                {
                    adapter.Fill(dt);
                }
            }
            return dt;
        }

        // 7. Lista las estilistas activas con su especialidad
        public DataTable ListarEstilistas()
        {
            DataTable dt = new DataTable();
            using (var conn = _conexion.ObtenerConexion())
            {
                string query = @"
                    SELECT 
                        EstilistaID, 
                        Nombre + ' (' + Especialidad + ')' AS NombreCompleto,
                        Nombre,
                        Especialidad
                    FROM Estilistas 
                    WHERE Activo = 1 
                    ORDER BY Nombre";
                using (var adapter = new SqlDataAdapter(query, conn))
                {
                    adapter.Fill(dt);
                }
            }
            return dt;
        }
    }
}