using NEGOCIOS;
using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace PRESENTACION
{
    public partial class frmPrincipal : Form
    {
        private readonly CitaService _citaService = new CitaService();
        private DataRowView _citaParaImprimir;

        public frmPrincipal()
        {
            InitializeComponent();

            this.Load += Form1_Load;
            dtpFecha.ValueChanged += Filtros_Changed;
            txtBuscarCliente.TextChanged += Filtros_Changed;
            cmbEstado.SelectedIndexChanged += Filtros_Changed;

            // Eventos para dibujar y detectar los 3 íconos en la columna ACCIONES
            dgvCitas.CellPainting += DgvCitas_CellPainting;
            dgvCitas.CellMouseClick += DgvCitas_CellMouseClick;
            dgvCitas.CellMouseMove += DgvCitas_CellMouseMove;

            ConectarBotonesLaterales(this);
        }

        private void ConectarBotonesLaterales(Control contenedor)
        {
            foreach (Control ctrl in contenedor.Controls)
            {
                if (ctrl is Button btn)
                {
                    string texto = btn.Text.Trim();
                    if (texto.IndexOf("Nueva Cita", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        btn.Click -= BtnNuevaCita_Click;
                        btn.Click += BtnNuevaCita_Click;
                    }
                    else if (texto.IndexOf("Cliente", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        btn.Click -= BtnNuevoCliente_Click;
                        btn.Click += BtnNuevoCliente_Click;
                    }
                }
                if (ctrl.HasChildren)
                    ConectarBotonesLaterales(ctrl);
            }
        }

        private void BtnNuevaCita_Click(object sender, EventArgs e)
        {
            using (FrmNuevaCita modalCita = new FrmNuevaCita())
            {
                if (modalCita.ShowDialog(this) == DialogResult.OK)
                {
                    CargarAgenda();
                }
            }
        }

        private void BtnNuevoCliente_Click(object sender, EventArgs e)
        {
            using (FrmNuevoCliente modalCliente = new FrmNuevoCliente())
            {
                modalCliente.ShowDialog(this);
            }
        }

        // Métodos requeridos por frmPrincipal.Designer.cs
        private void btnRegistrarCliente_Click(object sender, EventArgs e)
        {
            BtnNuevoCliente_Click(sender, e);
        }

        private void dgvCitas_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Manejado por DgvCitas_CellMouseClick
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            ConfigurarColumnasTabla();

            cmbEstado.Items.Clear();
            cmbEstado.Items.AddRange(new string[] { "Ver todas las Citas", "Pendiente", "Completada", "Cancelada" });
            cmbEstado.SelectedIndex = 0;

            CargarAgenda();
        }

        private void ConfigurarColumnasTabla()
        {
            dgvCitas.AutoGenerateColumns = false;
            dgvCitas.RowTemplate.Height = 36;

            bool existeColEstilista = false;

            foreach (DataGridViewColumn col in dgvCitas.Columns)
            {
                string titulo = col.HeaderText.Trim().ToUpper();

                if (titulo == "HORA") col.DataPropertyName = "HORA";
                else if (titulo == "CLIENTE") col.DataPropertyName = "CLIENTE";
                else if (titulo == "TELEFONO") col.DataPropertyName = "TELEFONO";
                else if (titulo == "SERVICIO") col.DataPropertyName = "SERVICIO";
                else if (titulo == "ESTILISTA")
                {
                    col.DataPropertyName = "ESTILISTA";
                    existeColEstilista = true;
                }
                else if (titulo == "DURACION") col.DataPropertyName = "DURACION";
                else if (titulo.Contains("PRECIO")) col.DataPropertyName = "PRECIO_TOTAL";
                else if (titulo.Contains("ANTICIPO")) col.DataPropertyName = "ANTICIPO";
                else if (titulo == "ESTADO") col.DataPropertyName = "ESTADO";
                else if (titulo == "ACCIONES")
                {
                    col.Name = "colAcciones";
                    col.Width = 125;
                }
            }

            if (!existeColEstilista && !dgvCitas.Columns.Contains("colEstilista"))
            {
                DataGridViewTextBoxColumn colEst = new DataGridViewTextBoxColumn
                {
                    Name = "colEstilista",
                    HeaderText = "ESTILISTA",
                    DataPropertyName = "ESTILISTA",
                    Width = 135
                };
                int idxInsertar = Math.Min(4, dgvCitas.Columns.Count);
                dgvCitas.Columns.Insert(idxInsertar, colEst);
            }

            if (!dgvCitas.Columns.Contains("colCitaID"))
            {
                DataGridViewTextBoxColumn colId = new DataGridViewTextBoxColumn
                {
                    Name = "colCitaID",
                    DataPropertyName = "CitaID",
                    Visible = false
                };
                dgvCitas.Columns.Add(colId);
            }
        }

        private void CargarAgenda()
        {
            try
            {
                DateTime fecha = dtpFecha.Value.Date;

                string buscar = txtBuscarCliente.Text.Trim();
                if (buscar.Equals("Buscar Cliente", StringComparison.OrdinalIgnoreCase))
                    buscar = "";

                string estado = cmbEstado.SelectedItem?.ToString() ?? "Ver todas las Citas";

                DataTable dt = _citaService.ObtenerAgendaDiaria(fecha, buscar, estado);
                dgvCitas.DataSource = dt;

                DataRow kpi = _citaService.ObtenerResumenKPI(fecha);
                lblCitas.Text = kpi["TotalCitas"].ToString();
                lblPendientes.Text = kpi["Pendientes"].ToString();
                lblAnticipos.Text = $"${Convert.ToDecimal(kpi["TotalAnticipos"]):N2}";
                lblEstimadas.Text = $"${Convert.ToDecimal(kpi["VentasEstimadas"]):N2}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar la agenda: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Filtros_Changed(object sender, EventArgs e)
        {
            CargarAgenda();
        }

        private (Rectangle btnCompletar, Rectangle btnCancelar, Rectangle btnImprimir) ObtenerRectangulosAcciones(Rectangle cellBounds)
        {
            int btnSize = 26;
            int espacio = 6;
            int totalAncho = (btnSize * 3) + (espacio * 2);
            int startX = cellBounds.X + (cellBounds.Width - totalAncho) / 2;
            int startY = cellBounds.Y + (cellBounds.Height - btnSize) / 2;

            Rectangle r1 = new Rectangle(startX, startY, btnSize, btnSize);
            Rectangle r2 = new Rectangle(startX + btnSize + espacio, startY, btnSize, btnSize);
            Rectangle r3 = new Rectangle(startX + (btnSize + espacio) * 2, startY, btnSize, btnSize);

            return (r1, r2, r3);
        }

        private void DgvCitas_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            if (dgvCitas.Columns[e.ColumnIndex].HeaderText.Trim().ToUpper() == "ACCIONES")
            {
                e.PaintBackground(e.CellBounds, true);
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                var (rCompletar, rCancelar, rImprimir) = ObtenerRectangulosAcciones(e.CellBounds);
                string estado = dgvCitas.Rows[e.RowIndex].Cells["ESTADO"].Value?.ToString() ?? "";
                bool esPendiente = estado == "Pendiente";

                // 1. Botón Palomilla Verde (Completar)
                Color colorVerde = esPendiente ? Color.FromArgb(22, 163, 74) : Color.FromArgb(180, 200, 185);
                using (SolidBrush b1 = new SolidBrush(colorVerde))
                    e.Graphics.FillRectangle(b1, rCompletar);
                using (Pen pCheck = new Pen(Color.White, 2.2f))
                {
                    e.Graphics.DrawLines(pCheck, new Point[]
                    {
                        new Point(rCompletar.X + 6, rCompletar.Y + 13),
                        new Point(rCompletar.X + 11, rCompletar.Y + 18),
                        new Point(rCompletar.X + 20, rCompletar.Y + 8)
                    });
                }

                // 2. Botón Cerrar Rojo (Cancelar)
                Color colorRojo = esPendiente ? Color.FromArgb(220, 38, 38) : Color.FromArgb(210, 180, 180);
                using (SolidBrush b2 = new SolidBrush(colorRojo))
                    e.Graphics.FillRectangle(b2, rCancelar);
                using (Pen pClose = new Pen(Color.White, 2.2f))
                {
                    e.Graphics.DrawLine(pClose, rCancelar.X + 7, rCancelar.Y + 7, rCancelar.X + 19, rCancelar.Y + 19);
                    e.Graphics.DrawLine(pClose, rCancelar.X + 19, rCancelar.Y + 7, rCancelar.X + 7, rCancelar.Y + 19);
                }

                // 3. Botón Impresora
                using (SolidBrush b3 = new SolidBrush(Color.FromArgb(37, 99, 235)))
                    e.Graphics.FillRectangle(b3, rImprimir);
                using (Pen pPrint = new Pen(Color.White, 1.6f))
                {
                    e.Graphics.DrawRectangle(pPrint, rImprimir.X + 8, rImprimir.Y + 5, 10, 4);
                    e.Graphics.DrawRectangle(pPrint, rImprimir.X + 5, rImprimir.Y + 9, 16, 8);
                    e.Graphics.FillRectangle(Brushes.White, rImprimir.X + 8, rImprimir.Y + 15, 10, 6);
                }

                e.Handled = true;
            }
        }

        private void DgvCitas_CellMouseMove(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0 &&
                dgvCitas.Columns[e.ColumnIndex].HeaderText.Trim().ToUpper() == "ACCIONES")
            {
                dgvCitas.Cursor = Cursors.Hand;
            }
            else
            {
                dgvCitas.Cursor = Cursors.Default;
            }
        }

        private void DgvCitas_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            if (dgvCitas.Columns[e.ColumnIndex].HeaderText.Trim().ToUpper() == "ACCIONES")
            {
                Rectangle cellBounds = dgvCitas.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, false);
                Point puntoClick = new Point(cellBounds.X + e.X, cellBounds.Y + e.Y);
                var (rCompletar, rCancelar, rImprimir) = ObtenerRectangulosAcciones(cellBounds);

                int citaId = Convert.ToInt32(dgvCitas.Rows[e.RowIndex].Cells["colCitaID"].Value);
                string estadoActual = dgvCitas.Rows[e.RowIndex].Cells["ESTADO"].Value?.ToString() ?? "";

                if (rCompletar.Contains(puntoClick))
                {
                    if (estadoActual != "Pendiente")
                    {
                        MessageBox.Show("Solo se pueden completar citas en estado Pendiente.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                    if (MessageBox.Show("¿Confirmar que esta cita fue COMPLETADA?", "Completar Cita", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        _citaService.CambiarEstadoCita(citaId, "Completada");
                        CargarAgenda();
                    }
                }
                else if (rCancelar.Contains(puntoClick))
                {
                    if (estadoActual != "Pendiente")
                    {
                        MessageBox.Show("Esta cita ya no se puede cancelar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                    if (MessageBox.Show("¿Seguro que deseas CANCELAR esta cita?", "Cancelar Cita", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                    {
                        _citaService.CambiarEstadoCita(citaId, "Cancelada");
                        CargarAgenda();
                    }
                }
                else if (rImprimir.Contains(puntoClick))
                {
                    _citaParaImprimir = (DataRowView)dgvCitas.Rows[e.RowIndex].DataBoundItem;
                    ImprimirComprobanteCita();
                }
            }
        }

        private void ImprimirComprobanteCita()
        {
            if (_citaParaImprimir == null) return;

            PrintDocument doc = new PrintDocument();
            doc.PrintPage += Doc_PrintPage;

            using (PrintPreviewDialog preview = new PrintPreviewDialog())
            {
                preview.Document = doc;
                preview.Width = 520;
                preview.Height = 650;
                preview.StartPosition = FormStartPosition.CenterParent;
                preview.ShowDialog(this);
            }
        }

        private void Doc_PrintPage(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            Font fontTitulo = new Font("Segoe UI", 16, FontStyle.Bold);
            Font fontSub = new Font("Segoe UI", 10, FontStyle.Bold);
            Font fontNormal = new Font("Segoe UI", 10);
            Font fontNegrita = new Font("Segoe UI", 10, FontStyle.Bold);

            int y = 40;
            int x = 50;

            g.DrawString("CITAFLOW | SALÓN DE BELLEZA", fontTitulo, Brushes.Black, x, y);
            y += 30;
            g.DrawString("Comprobante Oficial de Cita y Anticipo (30%)", fontSub, Brushes.DimGray, x, y);
            y += 25;
            g.DrawLine(Pens.Black, x, y, 450, y);
            y += 20;

            g.DrawString($"N° Turno / Cita: #{_citaParaImprimir["CitaID"]}", fontNegrita, Brushes.Black, x, y); y += 25;
            g.DrawString($"Fecha: {_citaParaImprimir["FECHA"]}   Hora: {_citaParaImprimir["HORA"]}", fontNormal, Brushes.Black, x, y); y += 25;
            g.DrawString($"Clienta: {_citaParaImprimir["CLIENTE"]}", fontNormal, Brushes.Black, x, y); y += 25;
            g.DrawString($"Teléfono: {_citaParaImprimir["TELEFONO"]}", fontNormal, Brushes.Black, x, y); y += 25;
            g.DrawString($"Servicio: {_citaParaImprimir["SERVICIO"]} ({_citaParaImprimir["DURACION"]})", fontNormal, Brushes.Black, x, y); y += 25;
            g.DrawString($"Estilista: {_citaParaImprimir["ESTILISTA"]}", fontNormal, Brushes.Black, x, y); y += 25;
            g.DrawString($"Estado Actual: {_citaParaImprimir["ESTADO"]}", fontNegrita, Brushes.Black, x, y); y += 30;

            g.DrawLine(Pens.Gray, x, y, 450, y);
            y += 20;

            decimal total = Convert.ToDecimal(_citaParaImprimir["PRECIO_TOTAL"]);
            decimal anticipo = Convert.ToDecimal(_citaParaImprimir["ANTICIPO"]);
            decimal restante = total - anticipo;

            g.DrawString($"Precio Total del Servicio: ${total:N2}", fontNormal, Brushes.Black, x, y); y += 25;
            g.DrawString($"Anticipo Pagado (30%):   ${anticipo:N2}", fontNegrita, Brushes.Black, x, y); y += 25;
            g.DrawString($"Método de Pago:          {_citaParaImprimir["METODO_PAGO"]}", fontNormal, Brushes.Black, x, y); y += 25;
            g.DrawString($"Saldo Restante (70%):    ${restante:N2}", fontNegrita, Brushes.Black, x, y); y += 35;

            g.DrawLine(Pens.Black, x, y, 450, y);
            y += 15;
            g.DrawString("Gracias por preferirnos. Presente este ticket al llegar.", new Font("Segoe UI", 9, FontStyle.Italic), Brushes.DimGray, x, y);
        }
    }
}