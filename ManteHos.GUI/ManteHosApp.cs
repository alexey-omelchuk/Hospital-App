using ManteHos.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing.Drawing2D;

namespace ManteHos.GUI
{
    public partial class ManteHosApp : ManteHosFormBase
    {
        public ManteHosApp()
        {
            InitializeComponent();
        }

        public ManteHosApp(IManteHosService s) : base(s)
        {
            this.InitializeComponent();
            
            UpdateUI(null);
            
            Estilos.HabilitarArrastre(this);
            Estilos.HabilitarArrastre(this.panel3, this);
            Estilos.HabilitarArrastre(this.panelVentana, this);
            Estilos.HabilitarArrastre(this.panelIncidencias, this);
            Estilos.HabilitarArrastre(this.panelOrdenesTrabajo, this);
            Estilos.HabilitarArrastre(this.panelUsuarioAbajo, this);
            Estilos.HabilitarArrastre(this.panelCambiarTema, this);
            Estilos.HabilitarArrastre(this.panelPrincipal, this);
            Estilos.HabilitarArrastre(this.panelLogin, this);
            Estilos.HabilitarArrastre(this.panelBotones, this);

            

            Estilos.SincronizarHover(btnEmpleados, iconEmpleados);
            Estilos.SincronizarHover(btnIncidencia, iconIncidencias);
            Estilos.SincronizarHover(btnOrdenesTrabajo, iconOrdenesTrabajo);
            Estilos.SincronizarHover(btnCambiarTema, iconCambiarTema);
            Ventana();
            Estilos.AplicarTema(this);

        }

        private void Ventana()
        {
            // configuración para dibujo suave
            this.DoubleBuffered = true;
            this.ResizeRedraw = true;

            // quitar bordes y centrar
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;

            // esto redondea la ventana y permite moverla automáticamente
            Estilos.Redondear(this, 30);
            
            button1.FlatStyle = FlatStyle.Flat;
            button1.FlatAppearance.BorderSize = 0;
            button1.BackColor = Color.White;
            button1.ForeColor = Color.FromArgb(43, 50, 178);
            AplicarTemaGlobal();
        }

        private void ManteHosApp_Load(object sender, EventArgs e)
        {
            UpdateUI(null);
            MostrarPanelPrincipal(panelLogin, panelBlueEmpleados);
        }

        private bool EjecutarLogin()
        {
            LoginForm loginWindow = new LoginForm(_service);

            
            DialogResult result = loginWindow.ShowDialog();

            if (result == DialogResult.OK)
            {
                try
                {
                    var empleado = _service.UserLogged();
                    
                    UpdateUI(empleado);
                    Estilos.AplicarTema(this);

                    MostrarPanelPrincipal(panelPrincipal, null);
                    ConfigurarBienvenidaModerna(panelPrincipal, empleado.FullName);

                    return true; 
                }
                catch
                {
                    UpdateUI(null);
                    return false;
                }
            }

            //continuar sin usuario
            else if (result == DialogResult.Ignore)
            {
                MessageBox.Show("Accediendo sin usuario. No tiene permisos para realizar acciones.",
                                "Modo Solo Vista", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                UpdateUI(null);
                Estilos.AplicarTema(this);

                MostrarPanelPrincipal(panelPrincipal, null);
                ConfigurarBienvenidaModerna(panelPrincipal, "Invitado");

                return true;
            }

            else
            {
                Estilos.AplicarTema(this);

                return false;
            }

        }

        private void UpdateUI(ManteHos.Entities.Employee employee)
        {
            // determinar si hay alguien logueado
            bool isLogged = (employee != null);

            

            // menú Superior - Archivo/Sesión
            loginToolStripMenuItem.Enabled = !isLogged;
            logToolStripMenuItem.Enabled = isLogged;

            // menu Superior - Incidencias
            incidenciasToolStripMenuItem.Enabled = false;
            informarToolStripMenuItem.Enabled = false;
            revisarToolStripMenuItem.Enabled = false;

            // menu Superior - Órdenes de Trabajo
            ordenesTrabajoToolStripMenuItem.Enabled = false;
            asignarToolStripMenuItem.Enabled = false;
            cerrarToolStripMenuItem.Enabled = false;

            // botones Menú Lateral (Izquierdo)
            btnIncidencia.Enabled = false;
            iconIncidencias.Enabled = false;
            btnOrdenesTrabajo.Enabled = false;
            iconOrdenesTrabajo.Enabled = false;

            // paneles internos

            //      Incidencias: Informar 
            btnInformarIncidencia.Enabled = false;
            labelInformarIncidencia.Enabled = false;
            panelInformarIncidencia.Enabled = false;

            //      Incidencias: Revisar  
            btnRevisar.Enabled = false;
            labelRevisarIncidencia.Enabled = false;
            panelRevisarIncidencia.Enabled = false;

            //       Órdenes: Asignar
            btnAsignarTrabajo.Enabled = false;
            labelAsignarTrabajo.Enabled = false;
            panelOrdenesTrabajoAsignarTrabajo.Enabled = false;

            //       Órdenes: Cerrar
            btnTrabajoCerrar.Enabled = false;
            Cerrar.Enabled = false; 
            panelOrdenesTrabajoCerrar.Enabled = false;

            // Gestion login y logout
            btnEmpleados.Enabled = true;
            iconEmpleados.Enabled = true;
            btnCambiarTema.Enabled = true;

            if (isLogged)
            {
                userName.Text = employee.FullName;
                label9.Text = "¡Bienvenido " + employee.FullName + "!";

                panelBlueEmpleados.Visible = false;

                // mostrar cerrar sesion
                panelLoginCerrarSesion.Visible = true;
                panelLoginCerrarSesion.Enabled = true;

                panelLoginIniciarSesion.Visible = true;
                panelLoginIniciarSesion.Enabled = false;
            }
            else
            {
                userName.Text = "Anónimo";
                panelBlueEmpleados.Visible = true;

                // Mostrar inciar sesion
                panelLoginCerrarSesion.Visible = true;
                panelLoginCerrarSesion.Enabled = false;

                panelLoginIniciarSesion.Visible = true;
                panelLoginIniciarSesion.Enabled = true;
            }

            
            if (isLogged)
            {
                // todos pueden ver el menú de incidencias e informar
                incidenciasToolStripMenuItem.Enabled = true;
                btnIncidencia.Enabled = true;
                iconIncidencias.Enabled = true;

                informarToolStripMenuItem.Enabled = true;

                // habilitar bloque Informar
                btnInformarIncidencia.Enabled = true;
                labelInformarIncidencia.Enabled = true;
                panelInformarIncidencia.Enabled = true;

                // jefe solo REVISAR incidencias 
                if (employee is ManteHos.Entities.Head)
                {
                    revisarToolStripMenuItem.Enabled = true;
                    btnRevisar.Enabled = true;
                    labelRevisarIncidencia.Enabled = true;
                    panelRevisarIncidencia.Enabled = true;
                }

        // maestro solo ASIGNA órdenes
        else if (employee is ManteHos.Entities.Master)
                {
                    // acceso al menú lateral de Órdenes
                    ordenesTrabajoToolStripMenuItem.Enabled = true;
                    btnOrdenesTrabajo.Enabled = true;
                    iconOrdenesTrabajo.Enabled = true;

                    // asignar Trabajo
                    asignarToolStripMenuItem.Enabled = true;
                    btnAsignarTrabajo.Enabled = true;
                    labelAsignarTrabajo.Enabled = true;
                    panelOrdenesTrabajoAsignarTrabajo.Enabled = true;
                }

        // operario solo CIERRA órdenes 
        else if (employee is ManteHos.Entities.Operator)
                {
                    // acceso al menú lateral
                    ordenesTrabajoToolStripMenuItem.Enabled = true;
                    btnOrdenesTrabajo.Enabled = true;
                    iconOrdenesTrabajo.Enabled = true;

                    // cerrar Trabajo
                    cerrarToolStripMenuItem.Enabled = true;
                    btnTrabajoCerrar.Enabled = true;
                    Cerrar.Enabled = true;
                    panelOrdenesTrabajoCerrar.Enabled = true;
                }
            }

            Estilos.AplicarTema(this);
        }

        private void archivoToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }

        private void verInventarioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ManteHos.GUI.ManagePartsForm form = new ManteHos.GUI.ManagePartsForm(_service);
            form.ShowDialog();
        }

        private void logToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show("¿Está seguro de que desea cerrar la sesión?", "Confirmar cierre de sesión", 
                                                    MessageBoxButtons.YesNo,
                                                     MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                _service.Logout(true);
                MessageBox.Show("Sesión cerrada correctamente", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                UpdateUI(null); // bloqueamos los menús

                MostrarPanelPrincipal(panelLogin, panelBlueEmpleados);
                Estilos.AplicarTema(this);

                
            }
        }

        private void loginToolStripMenuItem_Click(object sender, EventArgs e)
        {
            bool loginExitoso = EjecutarLogin();

            if (loginExitoso && _service.UserLogged() != null)
            {
                MostrarPanelPrincipal(panelPrincipal, null);
            }
        }

        private void informarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AddIncidentForm form = new AddIncidentForm(_service);
            form.ShowDialog();
        }

        private void revisarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ReviewIncidentForm form = new ReviewIncidentForm(_service);
            form.ShowDialog();
        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void asignarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            

            AssignWorkOrderChooseIdForm form = new AssignWorkOrderChooseIdForm(_service);
            form.ShowDialog();
        }

        private void cerrarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CloseWorkOrderChooseIdForm form = new CloseWorkOrderChooseIdForm(_service);
            form.ShowDialog();
        }

        private void MostrarPanelPrincipal(Panel panelSeleccionado, Panel indicadorAzul)
        {
            // 1. Ocultar TODOS los paneles de contenido
            panelPrincipal.Visible = false;
            panelLogin.Visible = false;
            panelIncidencias.Visible = false;
            panelOrdenesTrabajo.Visible = false;
            panelCambiarTema.Visible = false;

            // 2. Ocultar TODOS los indicadores azules (las barritas al lado del botón)
            panelBlueEmpleados.Visible = false;
            panelBlueIncidencia.Visible = false;
            panelBlueOrdenTrabajo.Visible = false;
            panelBlueCambiarTema.Visible = false;

            // 3. Mostrar SOLO el panel y el indicador solicitados
            if (panelSeleccionado != null) panelSeleccionado.Visible = true;
            if (indicadorAzul != null) indicadorAzul.Visible = true;
        }

        private void button5_Click(object sender, EventArgs e)
        {

        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void btnEmpleados_Click(object sender, EventArgs e)
        {
            MostrarPanelPrincipal(panelLogin, panelBlueEmpleados);
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click_1(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }
        

        private void label9_Click(object sender, EventArgs e)
        {
        }

        private void btnCambiarTema_Click(object sender, EventArgs e)
        {
            MostrarPanelPrincipal(panelCambiarTema, panelBlueCambiarTema);
        }

        private void btnOrdenesTrabajo_Click(object sender, EventArgs e)
        {
            MostrarPanelPrincipal(panelOrdenesTrabajo, panelBlueOrdenTrabajo);
        }

        private void btnIncidencias_Click(object sender, EventArgs e)
        {
            MostrarPanelPrincipal(panelIncidencias, panelBlueIncidencia);
        }

        private void minimizarVentana(object sender, EventArgs e)
        {
            Timer timerFade = new Timer();
            timerFade.Interval = 10; 
            timerFade.Tick += (s, args) =>
            {
                // reducimos la opacidad
                if (this.Opacity > 0.0)
                {
                    this.Opacity -= 0.1;
                }
                else
                {
                   
                    timerFade.Stop();
                    timerFade.Dispose();
                    this.WindowState = FormWindowState.Minimized;

                    this.Opacity = 1.0;
                }
            };
            timerFade.Start();
        }


        private void AplicarTemaGlobal()
        {
            foreach (Form ventana in Application.OpenForms)
            {
                Estilos.AplicarTema(ventana); // estilo
            }
            
        }

        private void ActualizarTodo()
        {
            foreach (Form ventana in Application.OpenForms)
            {
                Estilos.AplicarTema(ventana); // estilo
            }
            
        }

        private void cambiarTemaOscuro(object sender, EventArgs e)
        {
            Estilos.EsOscuro = true;
            ActualizarTodo();
            panelVentana.BackColor = System.Drawing.Color.FromArgb(35, 37, 41);
            userName.BackColor = Color.Transparent;
            userName.ForeColor = Color.White;
            button1.BackColor = Color.Transparent;
            button1.ForeColor = Color.White;
        }

       
        private void cambiarTemaClaro(object sender, EventArgs e)
        {
            Estilos.EsOscuro = false;
            ActualizarTodo();
            panelVentana.BackColor = System.Drawing.Color.FromArgb(35, 37, 41);
            userName.BackColor = Color.Transparent;
            userName.ForeColor = Color.White;

            Color grisClaro = Color.FromArgb(230, 230, 230);
            button1.BackColor = grisClaro;
            button1.ForeColor = System.Drawing.Color.FromArgb(35, 37, 41);

        }

        private void ConfigurarBienvenidaModerna(Panel panelDestino, string userName)
        {
            // limpieza y Fondo Degradado
            panelDestino.Controls.Clear();
            panelDestino.Paint += (s, e) =>
            {
                using (LinearGradientBrush brush = new LinearGradientBrush(
                    panelDestino.ClientRectangle,
                    Color.FromArgb(30, 30, 35),
                    Color.FromArgb(20, 25, 40),
                    45F))
                {
                    e.Graphics.FillRectangle(brush, panelDestino.ClientRectangle);
                }
            };

            // tarjeta Central
            Panel panelGlass = new Panel();
            panelGlass.Size = new Size(500, 350);
            panelGlass.Location = new Point(
                (panelDestino.Width - panelGlass.Size.Width) / 2,
                (panelDestino.Height - panelGlass.Size.Height) / 2
            );
            panelGlass.BackColor = Color.FromArgb(45, 47, 55);

            panelGlass.Padding = new Padding(20, 140, 20, 20);

            panelGlass.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                Rectangle rectPanel = panelGlass.ClientRectangle;
                rectPanel.Width--; rectPanel.Height--;
                using (Pen pen = new Pen(Color.FromArgb(50, 255, 255, 255), 1))
                {
                    e.Graphics.DrawRectangle(pen, rectPanel);
                }
            };

            
            PictureBox pbAvatar = new PictureBox();
            pbAvatar.Size = new Size(100, 100); 
            pbAvatar.SizeMode = PictureBoxSizeMode.Zoom; 
            pbAvatar.BackColor = Color.Transparent; 

            pbAvatar.Location = new Point((panelGlass.Width - pbAvatar.Width) / 2, 30);

            try
            {
                pbAvatar.Image = Properties.Resources.login__1_; 
            }
            catch
            {
                pbAvatar.BackColor = Color.Red;
            }

            // fecha Actual
            Label lblDate = new Label();
            lblDate.Text = DateTime.Now.ToString("D", new System.Globalization.CultureInfo("es-ES"));
            lblDate.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lblDate.ForeColor = Color.FromArgb(0, 160, 230);
            lblDate.AutoSize = false;
            lblDate.Size = new Size(panelGlass.Width - 40, 25);
            lblDate.TextAlign = ContentAlignment.MiddleCenter;
            lblDate.Dock = DockStyle.Top;
            lblDate.BackColor = Color.Transparent;

            // título
            Label lblTitle = new Label();
            lblTitle.Text = $"¡Bienvenido {userName}!";
            lblTitle.Font = new Font("Segoe UI", 24, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.AutoSize = false;
            lblTitle.Size = new Size(panelGlass.Width - 40, 50);
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblTitle.Dock = DockStyle.Top;
            lblTitle.BackColor = Color.Transparent;

            // subtítulo
            Label lblSubtitle = new Label();
            lblSubtitle.Text = "Tu panel de control está listo.\nSelecciona una opción para empezar.";
            lblSubtitle.Font = new Font("Segoe UI", 11, FontStyle.Regular);
            lblSubtitle.ForeColor = Color.FromArgb(180, 180, 180);
            lblSubtitle.AutoSize = false;
            lblSubtitle.Size = new Size(panelGlass.Width - 40, 60);
            lblSubtitle.TextAlign = ContentAlignment.TopCenter;
            lblSubtitle.Dock = DockStyle.Top;
            lblSubtitle.BackColor = Color.Transparent;

            // primero el PictureBox 
            panelGlass.Controls.Add(pbAvatar);

            // luego las etiquetas 
            panelGlass.Controls.Add(lblSubtitle);
            panelGlass.Controls.Add(lblTitle);
            panelGlass.Controls.Add(lblDate);

            panelDestino.Controls.Add(panelGlass);

            panelDestino.Resize += (s, e) => {
                panelGlass.Location = new Point(
                    (panelDestino.Width - panelGlass.Width) / 2,
                    (panelDestino.Height - panelGlass.Height) / 2
                );
                panelDestino.Invalidate();
            };
        }
    }
}