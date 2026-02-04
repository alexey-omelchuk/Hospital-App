using ManteHos.Services;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace ManteHos.GUI
{
    public partial class LoginForm : ManteHosFormBase
    {
        public LoginForm()
        {
            InitializeComponent();
            ConfigurarFormulario();
        }

        public LoginForm(IManteHosService service) : base(service)
        {
            InitializeComponent();
            ConfigurarFormulario();

            // preparamos el campo de contraseña para que se lea bien al principio
            txtPassword.Text = "Contraseña";
            txtPassword.PasswordChar = '\0';

            // conectamos la logica para ocultar y mostrar asteriscos
            txtPassword.Enter += TxtPassword_Enter;
            txtPassword.Leave += TxtPassword_Leave;
        }

        private void ConfigurarFormulario()
        {
            // configuracion basica para que la ventana se vea moderna
            this.DoubleBuffered = true;
            this.ResizeRedraw = true;
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;

            // esto mantiene los bordes redondos si cambia de tamaño
            this.Resize += (s, e) => Estilos.Redondear(this, 30);

            Estilos.Redondear(this, 30);
            Estilos.HabilitarArrastre(this);
            Estilos.AplicarTema(this);
        }

        private void LoginForm_Paint(object sender, PaintEventArgs e)
        {
            // pintamos el fondo con un degradado oscuro elegante
            Color color1 = Color.FromArgb(18, 18, 18);
            Color color2 = Color.FromArgb(45, 48, 55);

            using (LinearGradientBrush brush = new LinearGradientBrush(this.ClientRectangle, color1, color2, 135F))
            {
                e.Graphics.FillRectangle(brush, this.ClientRectangle);
            }
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            // aseguramos que los textos tengan el color azulito correcto al cargar
            if (txtId != null) { txtId.ForeColor = Color.CornflowerBlue; }
            if (txtPassword != null) { txtPassword.ForeColor = Color.CornflowerBlue; }
            if (label4 != null) { label4.ForeColor = Color.CornflowerBlue; }
            if (label5 != null) { label5.ForeColor = Color.CornflowerBlue; }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                // comprobamos que el usuario no intente entrar con los textos de relleno
                if (string.IsNullOrEmpty(txtId.Text) || txtId.Text == "Identificador" ||
                    string.IsNullOrEmpty(txtPassword.Text) || txtPassword.Text == "Contraseña")
                {
                    MessageBox.Show("Por favor, rellene todos los campos.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // intentamos hacer login en el servicio
                _service.Login(txtId.Text, txtPassword.Text);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (ServiceException ex)
            {
                MessageBox.Show(ex.Message, "Error de Acceso", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void salir(object sender, EventArgs e) => Application.Exit();

        private void label3_Click(object sender, EventArgs e)
        {
            // entrar como invitado sin credenciales
            this.DialogResult = DialogResult.Ignore;
            this.Close();
        }

        // --- gestion de los textos de relleno ---

        // logica simple para el identificador
        private void txtId_Enter(object sender, EventArgs e)
        {
            if (txtId.Text == "Identificador")
            {
                txtId.Text = "";
                txtId.ForeColor = Color.White;
            }
        }

        private void txtId_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtId.Text))
            {
                txtId.Text = "Identificador";
                txtId.ForeColor = Color.CornflowerBlue;
            }
        }

        // logica especial para la contraseña con asteriscos
        private void TxtPassword_Enter(object sender, EventArgs e)
        {
            // si va a escribir borramos la palabra y activamos los asteriscos
            if (txtPassword.Text == "Contraseña")
            {
                txtPassword.Text = "";
                txtPassword.ForeColor = Color.White;
                txtPassword.PasswordChar = '*';
            }
        }

        private void TxtPassword_Leave(object sender, EventArgs e)
        {
            // si lo deja vacio quitamos los asteriscos para que se lea la palabra
            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                txtPassword.Text = "Contraseña";
                txtPassword.ForeColor = Color.CornflowerBlue;
                txtPassword.PasswordChar = '\0';
            }
        }

        // eventos vacios para que no de error
        private void txtPassword_Enter(object sender, EventArgs e) { }
        private void txtPassword_Leave(object sender, EventArgs e) { }
        private void LoginForm_MouseDown(object sender, MouseEventArgs e) { }
        private void LoginForm_MouseMove(object sender, MouseEventArgs e) { }
        private void LoginForm_MouseUp(object sender, MouseEventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void label4_Click(object sender, EventArgs e) { }
        private void label5_Click(object sender, EventArgs e) { }
        private void label6_Click(object sender, EventArgs e) { }
        private void pictureBox1_Click(object sender, EventArgs e) { }
        private void txtId_TextChanged(object sender, EventArgs e) { }
        private void label1_Click_1(object sender, EventArgs e) { }
    }
}