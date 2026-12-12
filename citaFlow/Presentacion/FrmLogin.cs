using NEGOCIOS;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace PRESENTACION
{
    public partial class FrmLogin : Form
    {
        private readonly UsuarioService _usuarioService = new UsuarioService();

        private TextBox txtUsuario;
        private TextBox txtClave;
        private CheckBox chkMostrarClave;
        private Button btnIngresar;
        private Button btnSalir;

        private readonly Color ColorBarraSuperior = Color.FromArgb(27, 22, 38);
        private readonly Color ColorMagenta = Color.FromArgb(184, 29, 120);
        private readonly Color ColorNegroCarbon = Color.FromArgb(33, 33, 33);
        private readonly Color ColorFondoGris = Color.FromArgb(241, 244, 248);

        public FrmLogin()
        {
            ConstruirInterfaz();
        }

        private void ConstruirInterfaz()
        {
            this.Text = "CitaFlow | Inicio de Sesión";
            this.Size = new Size(420, 460);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = ColorFondoGris;
            this.Font = new Font("Segoe UI", 9.5F);

            // Barra superior oscura
            Panel pnlTop = new Panel { Dock = DockStyle.Top, Height = 32, BackColor = ColorBarraSuperior };
            Label lblTop = new Label
            {
                Text = "  CitaFlow | Control de Acceso",
                ForeColor = ColorMagenta,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Location = new Point(10, 7),
                AutoSize = true
            };
            Button btnX = new Button
            {
                Text = "✕",
                Dock = DockStyle.Right,
                Width = 36,
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White,
                BackColor = ColorBarraSuperior,
                Cursor = Cursors.Hand
            };
            btnX.FlatAppearance.BorderSize = 0;
            btnX.Click += (s, e) => Application.Exit();
            pnlTop.Controls.AddRange(new Control[] { lblTop, btnX });

            // Encabezado
            Panel pnlHeader = new Panel { Dock = DockStyle.Top, Height = 95, BackColor = Color.White };
            Label lblMarca = new Label
            {
                Text = "CITAFLOW",
                Font = new Font("Segoe UI", 20F, FontStyle.Bold),
                ForeColor = ColorMagenta,
                Location = new Point(28, 16),
                AutoSize = true
            };
            Label lblSub = new Label
            {
                Text = "Salón de Belleza • Gestión de Agenda y Caja",
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.DimGray,
                Location = new Point(30, 56),
                AutoSize = true
            };
            Panel linea = new Panel { Dock = DockStyle.Bottom, Height = 1, BackColor = Color.FromArgb(220, 224, 230) };
            pnlHeader.Controls.AddRange(new Control[] { lblMarca, lblSub, linea });

            // Tarjeta de credenciales
            Panel pnlCard = new Panel
            {
                Location = new Point(28, 148),
                Size = new Size(364, 220),
                BackColor = Color.White
            };

            Label lblUser = new Label { Text = "USUARIO:", Font = new Font("Segoe UI", 8.5F, FontStyle.Bold), Location = new Point(22, 20), AutoSize = true };
            txtUsuario = new TextBox
            {
                Location = new Point(22, 42),
                Width = 320,
                Font = new Font("Segoe UI", 10.5F),
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblPass = new Label { Text = "CONTRASEÑA:", Font = new Font("Segoe UI", 8.5F, FontStyle.Bold), Location = new Point(22, 86), AutoSize = true };
            txtClave = new TextBox
            {
                Location = new Point(22, 108),
                Width = 320,
                Font = new Font("Segoe UI", 10.5F),
                BorderStyle = BorderStyle.FixedSingle,
                UseSystemPasswordChar = true
            };

            chkMostrarClave = new CheckBox
            {
                Text = "Mostrar contraseña",
                Location = new Point(22, 144),
                AutoSize = true,
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = Color.DimGray
            };
            chkMostrarClave.CheckedChanged += (s, e) => txtClave.UseSystemPasswordChar = !chkMostrarClave.Checked;

            Label lblHint = new Label
            {
                Text = "Demo: admin / 1234  ó  recepcion / 1234",
                Location = new Point(22, 182),
                AutoSize = true,
                Font = new Font("Segoe UI", 8F, FontStyle.Italic),
                ForeColor = Color.Gray
            };

            pnlCard.Controls.AddRange(new Control[] { lblUser, txtUsuario, lblPass, txtClave, chkMostrarClave, lblHint });

            // Botones inferiores
            btnIngresar = new Button
            {
                Text = "Iniciar Sesión",
                Location = new Point(28, 386),
                Size = new Size(200, 42),
                BackColor = ColorMagenta,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnIngresar.FlatAppearance.BorderSize = 0;
            btnIngresar.Click += BtnIngresar_Click;

            btnSalir = new Button
            {
                Text = "Salir",
                Location = new Point(240, 386),
                Size = new Size(152, 42),
                BackColor = ColorNegroCarbon,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnSalir.FlatAppearance.BorderSize = 0;
            btnSalir.Click += (s, e) => Application.Exit();

            this.AcceptButton = btnIngresar;
            this.Paint += (s, e) => ControlPaint.DrawBorder(e.Graphics, this.ClientRectangle, Color.FromArgb(200, 200, 210), ButtonBorderStyle.Solid);
            this.Controls.AddRange(new Control[] { pnlHeader, pnlTop, pnlCard, btnIngresar, btnSalir });
        }

        private void BtnIngresar_Click(object sender, EventArgs e)
        {
            try
            {
                string resultado = _usuarioService.IniciarSesion(txtUsuario.Text, txtClave.Text);
                if (resultado == "OK")
                {
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show(resultado, "Acceso Denegado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtClave.Clear();
                    txtClave.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al conectar con SQL Server: " + ex.Message, "Error de Conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}