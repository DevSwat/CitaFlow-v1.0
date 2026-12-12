using NEGOCIOS;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace PRESENTACION
{
    public partial class FrmNuevoCliente : Form
    {
        private readonly ClienteService _clienteService = new ClienteService();

        private TextBox txtNombre;
        private TextBox txtTelefono;
        private TextBox txtCorreo;
        private Button btnGuardar;
        private Button btnCancelar;

        // Paleta exacta de CitaFlow (frmPrincipal)
        private readonly Color ColorBarraSuperior = Color.FromArgb(27, 22, 38);
        private readonly Color ColorMagenta = Color.FromArgb(184, 29, 120);
        private readonly Color ColorNegroCarbon = Color.FromArgb(33, 33, 33);
        private readonly Color ColorFondoGris = Color.FromArgb(241, 244, 248);

        public FrmNuevoCliente()
        {
            ConstruirInterfaz();
        }

        private void ConstruirInterfaz()
        {
            this.Text = "CitaFlow | Registrar Nueva Clienta";
            this.Size = new Size(450, 410);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = ColorFondoGris;
            this.Font = new Font("Segoe UI", 9.5F);

            // 1. Barra de título oscura superior (idéntica a frmPrincipal)
            Panel pnlBarraTitulo = new Panel
            {
                Dock = DockStyle.Top,
                Height = 32,
                BackColor = ColorBarraSuperior
            };

            Label lblVentana = new Label
            {
                Text = "  CitaFlow | Registro de Clientas",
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

            // 2. Encabezado blanco (idéntico al header de Gestión de Agenda Diaria)
            Panel pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 68,
                BackColor = Color.White
            };

            Label lblTitulo = new Label
            {
                Text = "Registrar Nueva Clienta",
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                ForeColor = Color.FromArgb(25, 25, 25),
                Location = new Point(22, 12),
                AutoSize = true
            };

            Label lblSubtitulo = new Label
            {
                Text = "Ingresa los datos de contacto para agendar servicios en el salón",
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = Color.FromArgb(90, 90, 90),
                Location = new Point(23, 39),
                AutoSize = true
            };

            Panel lineaDivisoria = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 1,
                BackColor = Color.FromArgb(220, 224, 230)
            };

            pnlHeader.Controls.AddRange(new Control[] { lblTitulo, lblSubtitulo, lineaDivisoria });

            // 3. Contenedor principal blanco tipo tarjeta
            Panel pnlCard = new Panel
            {
                Location = new Point(22, 118),
                Size = new Size(406, 215),
                BackColor = Color.White
            };

            Label lblNombre = new Label
            {
                Text = "NOMBRE COMPLETO *:",
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                ForeColor = Color.FromArgb(50, 50, 50),
                Location = new Point(20, 18),
                AutoSize = true
            };
            txtNombre = new TextBox
            {
                Location = new Point(20, 38),
                Width = 366,
                Font = new Font("Segoe UI", 10F),
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblTelefono = new Label
            {
                Text = "TELÉFONO DE CONTACTO *:",
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                ForeColor = Color.FromArgb(50, 50, 50),
                Location = new Point(20, 78),
                AutoSize = true
            };
            txtTelefono = new TextBox
            {
                Location = new Point(20, 98),
                Width = 366,
                Font = new Font("Segoe UI", 10F),
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblCorreo = new Label
            {
                Text = "CORREO ELECTRÓNICO (OPCIONAL):",
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                ForeColor = Color.FromArgb(50, 50, 50),
                Location = new Point(20, 138),
                AutoSize = true
            };
            txtCorreo = new TextBox
            {
                Location = new Point(20, 158),
                Width = 366,
                Font = new Font("Segoe UI", 10F),
                BorderStyle = BorderStyle.FixedSingle
            };

            pnlCard.Controls.AddRange(new Control[] { lblNombre, txtNombre, lblTelefono, txtTelefono, lblCorreo, txtCorreo });

            // 4. Botones inferiores (Magenta y Negro Carbón)
            btnGuardar = new Button
            {
                Text = "+ Guardar Clienta",
                Location = new Point(22, 350),
                Size = new Size(200, 38),
                BackColor = ColorMagenta,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.Click += BtnGuardar_Click;

            btnCancelar = new Button
            {
                Text = "Cancelar",
                Location = new Point(234, 350),
                Size = new Size(194, 38),
                BackColor = ColorNegroCarbon,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9.5F),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnCancelar.FlatAppearance.BorderSize = 0;
            btnCancelar.Click += (s, e) => this.Close();

            // Borde sutil alrededor de la ventana modal
            this.Paint += (s, e) =>
            {
                ControlPaint.DrawBorder(e.Graphics, this.ClientRectangle, Color.FromArgb(200, 200, 210), ButtonBorderStyle.Solid);
            };

            this.Controls.AddRange(new Control[] { pnlHeader, pnlBarraTitulo, pnlCard, btnGuardar, btnCancelar });
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            string resultado = _clienteService.RegistrarCliente(txtNombre.Text, txtTelefono.Text, txtCorreo.Text);

            if (resultado == "OK")
            {
                MessageBox.Show("Clienta registrada exitosamente.", "CitaFlow", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show(resultado, "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void FrmNuevoCliente_Load(object sender, EventArgs e)
        {

        }
    }
}