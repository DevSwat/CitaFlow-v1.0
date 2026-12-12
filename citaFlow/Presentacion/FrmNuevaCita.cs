using NEGOCIOS;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace PRESENTACION
{
    public partial class FrmNuevaCita : Form
    {
        private readonly CitaService _citaService = new CitaService();
        private readonly ClienteService _clienteService = new ClienteService();

        private ComboBox cmbCliente;
        private ComboBox cmbServicio;
        private ComboBox cmbEstilista;
        private DateTimePicker dtpFechaCita;
        private DateTimePicker dtpHoraCita;

        // Controles de resumen y cobro
        private Label lblDetalleDuracion;
        private Label lblPrecioTotal;
        private Label lblAnticipo30;
        private ComboBox cmbMetodoPago;
        private TextBox txtMontoRecibido;
        private TextBox txtReferencia;
        private Label lblDevuelta;
        private Label lblSaldoRestante;

        private Button btnAgendar;
        private Button btnCancelar;

        private decimal _anticipoActual = 0;
        private decimal _precioActual = 0;

        // Paleta exacta de CitaFlow
        private readonly Color ColorBarraSuperior = Color.FromArgb(27, 22, 38);
        private readonly Color ColorMagenta = Color.FromArgb(184, 29, 120);
        private readonly Color ColorNegroCarbon = Color.FromArgb(33, 33, 33);
        private readonly Color ColorFondoGris = Color.FromArgb(241, 244, 248);
        private readonly Color ColorTarjetaVerdeMenta = Color.FromArgb(235, 249, 241);

        public FrmNuevaCita()
        {
            ConstruirInterfaz();
            CargarDatosIniciales();
        }

        private void FrmNuevaCita_Load(object sender, EventArgs e)
        {
            // Requerido por FrmNuevaCita.Designer.cs (Línea 40)
        }

        private void ConstruirInterfaz()
        {
            this.Text = "CitaFlow | Agendar y Cobrar Anticipo";
            this.Size = new Size(510, 730);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = ColorFondoGris;
            this.Font = new Font("Segoe UI", 9.5F);

            // 1. Barra de título oscura
            Panel pnlBarraTitulo = new Panel { Dock = DockStyle.Top, Height = 32, BackColor = ColorBarraSuperior };
            Label lblVentana = new Label
            {
                Text = "  CitaFlow | Agendamiento y Cobro de Anticipo (30%)",
                ForeColor = ColorMagenta,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Location = new Point(10, 7),
                AutoSize = true
            };
            Button btnCerrarX = new Button
            {
                Text = "✕",
                Dock = DockStyle.Right,
                Width = 36,
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White,
                BackColor = ColorBarraSuperior,
                Cursor = Cursors.Hand
            };
            btnCerrarX.FlatAppearance.BorderSize = 0;
            btnCerrarX.Click += (s, e) => this.Close();
            pnlBarraTitulo.Controls.Add(lblVentana);
            pnlBarraTitulo.Controls.Add(btnCerrarX);

            // 2. Encabezado blanco
            Panel pnlHeader = new Panel { Dock = DockStyle.Top, Height = 68, BackColor = Color.White };
            Label lblTitulo = new Label
            {
                Text = "Nueva Cita y Cobro de Reserva",
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                ForeColor = Color.FromArgb(25, 25, 25),
                Location = new Point(22, 12),
                AutoSize = true
            };
            Label lblSubtitulo = new Label
            {
                Text = "Asigna estilista, verifica disponibilidad horaria y procesa el 30% en caja",
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = Color.FromArgb(90, 90, 90),
                Location = new Point(23, 39),
                AutoSize = true
            };
            Panel lineaDivisoria = new Panel { Dock = DockStyle.Bottom, Height = 1, BackColor = Color.FromArgb(220, 224, 230) };
            pnlHeader.Controls.AddRange(new Control[] { lblTitulo, lblSubtitulo, lineaDivisoria });

            // 3. Tarjeta blanca de datos y caja
            Panel pnlCard = new Panel
            {
                Location = new Point(22, 115),
                Size = new Size(466, 540),
                BackColor = Color.White
            };

            Label lblCliente = new Label { Text = "SELECCIONAR CLIENTA:", Font = new Font("Segoe UI", 8F, FontStyle.Bold), Location = new Point(20, 14), AutoSize = true };
            cmbCliente = new ComboBox { Location = new Point(20, 34), Width = 426, Font = new Font("Segoe UI", 10F), DropDownStyle = ComboBoxStyle.DropDownList };

            Label lblServicio = new Label { Text = "SERVICIO SOLICITADO:", Font = new Font("Segoe UI", 8F, FontStyle.Bold), Location = new Point(20, 70), AutoSize = true };
            cmbServicio = new ComboBox { Location = new Point(20, 90), Width = 426, Font = new Font("Segoe UI", 10F), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbServicio.SelectedIndexChanged += (s, e) => ActualizarCalculosServicio();

            Label lblEstilista = new Label { Text = "ESTILISTA DISPONIBLE:", Font = new Font("Segoe UI", 8F, FontStyle.Bold), Location = new Point(20, 126), AutoSize = true };
            cmbEstilista = new ComboBox { Location = new Point(20, 146), Width = 426, Font = new Font("Segoe UI", 10F), DropDownStyle = ComboBoxStyle.DropDownList };

            Label lblFecha = new Label { Text = "FECHA DE LA CITA:", Font = new Font("Segoe UI", 8F, FontStyle.Bold), Location = new Point(20, 182), AutoSize = true };
            dtpFechaCita = new DateTimePicker { Location = new Point(20, 202), Width = 235, Font = new Font("Segoe UI", 10F), Format = DateTimePickerFormat.Short, MinDate = DateTime.Today };

            Label lblHora = new Label { Text = "HORA DE INICIO:", Font = new Font("Segoe UI", 8F, FontStyle.Bold), Location = new Point(270, 182), AutoSize = true };
            dtpHoraCita = new DateTimePicker { Location = new Point(270, 202), Width = 176, Font = new Font("Segoe UI", 10F), Format = DateTimePickerFormat.Custom, CustomFormat = "hh:mm tt", ShowUpDown = true };

            // Tarjeta verde menta de cálculo del 30%
            Panel pnlResumen = new Panel { Location = new Point(20, 242), Size = new Size(426, 86), BackColor = ColorTarjetaVerdeMenta };
            lblDetalleDuracion = new Label { Text = "DURACIÓN: 0 MIN", Font = new Font("Segoe UI", 8F, FontStyle.Bold), ForeColor = Color.FromArgb(70, 85, 75), Location = new Point(14, 10), AutoSize = true };
            lblPrecioTotal = new Label { Text = "TOTAL SERVICIO: $0.00", Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Location = new Point(14, 32), AutoSize = true };
            lblAnticipo30 = new Label { Text = "ANTICIPO A COBRAR (30%): $0.00", Font = new Font("Segoe UI", 11.5F, FontStyle.Bold), ForeColor = ColorMagenta, Location = new Point(14, 56), AutoSize = true };
            pnlResumen.Controls.AddRange(new Control[] { lblDetalleDuracion, lblPrecioTotal, lblAnticipo30 });

            // Sección de Cobro en Caja
            Label lblSeccionPago = new Label
            {
                Text = "PROCESAR COBRO DEL ANTICIPO EN SISTEMA",
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                ForeColor = ColorMagenta,
                Location = new Point(20, 340),
                AutoSize = true
            };

            Label lblMetodo = new Label { Text = "MÉTODO DE PAGO:", Font = new Font("Segoe UI", 8F, FontStyle.Bold), Location = new Point(20, 366), AutoSize = true };
            cmbMetodoPago = new ComboBox { Location = new Point(20, 386), Width = 200, Font = new Font("Segoe UI", 10F), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbMetodoPago.Items.AddRange(new string[] { "Efectivo", "Tarjeta Débito/Crédito", "Transferencia" });
            cmbMetodoPago.SelectedIndex = 0;
            cmbMetodoPago.SelectedIndexChanged += CmbMetodoPago_SelectedIndexChanged;

            Label lblRecibido = new Label { Text = "MONTO RECIBIDO ($):", Font = new Font("Segoe UI", 8F, FontStyle.Bold), Location = new Point(236, 366), AutoSize = true };
            txtMontoRecibido = new TextBox { Location = new Point(236, 386), Width = 210, Font = new Font("Segoe UI", 10F, FontStyle.Bold), BorderStyle = BorderStyle.FixedSingle };
            txtMontoRecibido.TextChanged += (s, e) => CalcularCambio();

            Label lblRef = new Label { Text = "N° REFERENCIA / AUTORIZACIÓN (TARJETA O TRANSFERENCIA):", Font = new Font("Segoe UI", 8F, FontStyle.Bold), Location = new Point(20, 424), AutoSize = true };
            txtReferencia = new TextBox { Location = new Point(20, 444), Width = 426, Font = new Font("Segoe UI", 9.5F), BorderStyle = BorderStyle.FixedSingle, Enabled = false };

            lblDevuelta = new Label
            {
                Text = "Devuelta / Cambio: $0.00",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(22, 101, 52),
                Location = new Point(20, 482),
                AutoSize = true
            };

            lblSaldoRestante = new Label
            {
                Text = "Saldo pendiente el día de la cita (70%): $0.00",
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = Color.DimGray,
                Location = new Point(20, 506),
                AutoSize = true
            };

            pnlCard.Controls.AddRange(new Control[]
            {
                lblCliente, cmbCliente, lblServicio, cmbServicio, lblEstilista, cmbEstilista,
                lblFecha, dtpFechaCita, lblHora, dtpHoraCita,
                pnlResumen, lblSeccionPago, lblMetodo, cmbMetodoPago,
                lblRecibido, txtMontoRecibido, lblRef, txtReferencia,
                lblDevuelta, lblSaldoRestante
            });

            // 4. Botones inferiores
            btnAgendar = new Button
            {
                Text = "Cobrar Anticipo y Agendar",
                Location = new Point(22, 670),
                Size = new Size(240, 42),
                BackColor = ColorMagenta,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnAgendar.FlatAppearance.BorderSize = 0;
            btnAgendar.Click += BtnAgendar_Click;

            btnCancelar = new Button
            {
                Text = "Cancelar",
                Location = new Point(274, 670),
                Size = new Size(214, 42),
                BackColor = ColorNegroCarbon,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9.5F),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnCancelar.FlatAppearance.BorderSize = 0;
            btnCancelar.Click += (s, e) => this.Close();

            this.Paint += (s, e) => ControlPaint.DrawBorder(e.Graphics, this.ClientRectangle, Color.FromArgb(200, 200, 210), ButtonBorderStyle.Solid);
            this.Controls.AddRange(new Control[] { pnlHeader, pnlBarraTitulo, pnlCard, btnAgendar, btnCancelar });
        }

        private void CargarDatosIniciales()
        {
            cmbCliente.DataSource = _clienteService.ListarClientes();
            cmbCliente.DisplayMember = "Nombre";
            cmbCliente.ValueMember = "ClienteID";

            cmbServicio.DataSource = _citaService.ListarServicios();
            cmbServicio.DisplayMember = "NombreServicio";
            cmbServicio.ValueMember = "ServicioID";

            cmbEstilista.DataSource = _citaService.ListarEstilistas();
            cmbEstilista.DisplayMember = "NombreCompleto";
            cmbEstilista.ValueMember = "EstilistaID";

            ActualizarCalculosServicio();
        }

        private void ActualizarCalculosServicio()
        {
            if (cmbServicio.SelectedItem is DataRowView row)
            {
                _precioActual = Convert.ToDecimal(row["Precio"]);
                int duracion = Convert.ToInt32(row["DuracionMin"]);
                _anticipoActual = _citaService.CalcularAnticipo(_precioActual);
                decimal saldo70 = _precioActual - _anticipoActual;

                lblDetalleDuracion.Text = $"DURACIÓN ESTIMADA: {duracion} MINUTOS";
                lblPrecioTotal.Text = $"PRECIO TOTAL: ${_precioActual:N2}";
                lblAnticipo30.Text = $"ANTICIPO A COBRAR (30%): ${_anticipoActual:N2}";
                lblSaldoRestante.Text = $"Saldo pendiente el día de la cita (70%): ${saldo70:N2}";

                if (cmbMetodoPago != null && cmbMetodoPago.SelectedItem?.ToString() != "Efectivo")
                    txtMontoRecibido.Text = _anticipoActual.ToString("0.00");

                CalcularCambio();
            }
        }

        private void CmbMetodoPago_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool esEfectivo = cmbMetodoPago.SelectedItem?.ToString() == "Efectivo";
            txtReferencia.Enabled = !esEfectivo;
            if (esEfectivo)
            {
                txtReferencia.Clear();
            }
            else
            {
                txtMontoRecibido.Text = _anticipoActual.ToString("0.00");
            }
            CalcularCambio();
        }

        private void CalcularCambio()
        {
            if (decimal.TryParse(txtMontoRecibido.Text, out decimal recibido))
            {
                decimal cambio = recibido - _anticipoActual;
                if (cambio >= 0)
                {
                    lblDevuelta.ForeColor = Color.FromArgb(22, 101, 52);
                    lblDevuelta.Text = $"Devuelta / Cambio: ${cambio:N2}";
                }
                else
                {
                    lblDevuelta.ForeColor = Color.Crimson;
                    lblDevuelta.Text = $"Faltan: ${Math.Abs(cambio):N2} para cubrir el 30%";
                }
            }
            else
            {
                lblDevuelta.ForeColor = Color.Crimson;
                lblDevuelta.Text = "Ingrese un monto válido";
            }
        }

        private void BtnAgendar_Click(object sender, EventArgs e)
        {
            if (cmbCliente.SelectedValue == null || cmbServicio.SelectedValue == null || cmbEstilista.SelectedValue == null)
            {
                MessageBox.Show("Debes seleccionar clienta, servicio y estilista.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtMontoRecibido.Text, out decimal montoRecibido))
            {
                MessageBox.Show("Ingresa el monto recibido en caja para procesar el cobro del 30%.", "Cobro Requerido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMontoRecibido.Focus();
                return;
            }

            int clienteId = Convert.ToInt32(cmbCliente.SelectedValue);
            int servicioId = Convert.ToInt32(cmbServicio.SelectedValue);
            int estilistaId = Convert.ToInt32(cmbEstilista.SelectedValue);
            string metodoPago = cmbMetodoPago.SelectedItem.ToString();

            DataRowView servicioRow = (DataRowView)cmbServicio.SelectedItem;
            int duracionMin = Convert.ToInt32(servicioRow["DuracionMin"]);

            DateTime fechaInicio = dtpFechaCita.Value.Date.Add(new TimeSpan(dtpHoraCita.Value.Hour, dtpHoraCita.Value.Minute, 0));

            string resultado = _citaService.RegistrarCitaConPago(
                clienteId, servicioId, estilistaId, fechaInicio, duracionMin,
                _precioActual, metodoPago, montoRecibido, txtReferencia.Text);

            if (resultado == "OK")
            {
                decimal devuelta = montoRecibido - _anticipoActual;
                MessageBox.Show(
                    $"¡Cobro procesado y cita agendada!\n\n" +
                    $"• Estilista asignada: {cmbEstilista.Text}\n" +
                    $"• Anticipo cobrado (30%): ${_anticipoActual:N2}\n" +
                    $"• Método de pago: {metodoPago}\n" +
                    $"• Devuelta entregada: ${devuelta:N2}",
                    "CitaFlow - Pago Exitoso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show(resultado, "No se pudo procesar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}