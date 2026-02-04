using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace ManteHos.GUI
{
    public static class Estilos
    {
        public static bool EsOscuro = true;

        // =========================================================
        // 1. PALETA DE COLORES
        // =========================================================

        // --- MODO OSCURO ---
        private static readonly Color Dark_Fondo = Color.FromArgb(30, 30, 30);
        private static readonly Color Dark_PanelLat = Color.FromArgb(35, 37, 41);
        private static readonly Color Dark_PanelCard = Color.FromArgb(45, 45, 48);
        private static readonly Color Dark_Texto = Color.FromArgb(240, 240, 240);
        private static readonly Color Dark_BtnPrim = Color.FromArgb(0, 120, 215);
        private static readonly Color Dark_BtnDanger = Color.FromArgb(180, 40, 40);

        // --- MODO CLARO ---
        private static readonly Color Light_Fondo = Color.FromArgb(245, 247, 249);
        private static readonly Color Light_PanelLat = Color.FromArgb(230, 230, 230);
        private static readonly Color Light_PanelCard = Color.White;
        private static readonly Color Light_Texto = Color.FromArgb(30, 30, 30);
        private static readonly Color Light_BtnPrim = Color.FromArgb(0, 90, 158);
        private static readonly Color Light_BtnDanger = Color.FromArgb(200, 50, 50);

        // --- COLORES DESACTIVADOS ---
        private static readonly Color Dark_Disabled_Fondo = Color.FromArgb(55, 55, 58);
        private static readonly Color Light_Disabled_Fondo = Color.FromArgb(225, 225, 225);

        private static readonly Color Disabled_Texto = Color.FromArgb(100, 100, 100);      // Genérico
        private static readonly Color Disabled_Texto_Dark = Color.FromArgb(100, 100, 100); // Para fondo oscuro
        private static readonly Color Disabled_Texto_Light = Color.FromArgb(160, 160, 160);// Para fondo claro

        

        // --- COLORES HOVER ---
        private static readonly Color Hover_Dark = Color.FromArgb(45, 45, 48); // Un poco más claro que el fondo
        private static readonly Color Hover_Light = Color.FromArgb(230, 230, 235);
        private static readonly Color ColorHoverMenu = Color.FromArgb(60, 63, 65);

        // =========================================================
        // 2. LÓGICA CENTRAL DE APLICACIÓN
        // =========================================================

        public static void AplicarTema(Form form)
        {
            EstiloFormulario(form);

            if (form.Name == "ManteHosApp" || form is ManteHosApp)
            {
                AplicarTemaManteHosApp(form);
            }
            else if (form.Name == "LoginForm")
            {
                Control btn = Buscar(form, "button1");
                if (btn != null) EstiloBotonLoginBlanco((Button)btn);

                // Si quisieras aplicar al botón de salir también
                // Control btnSal = Buscar(form, "btnSalir"); // Ajusta el nombre
                // if (btnSal != null) EstiloBotonTransparente(btnSal);
            }
            // Soporte para AddIncidentForm si lo necesitas igual
            else if (form.Name == "AddIncidentForm")
            {
                Control btn = Buscar(form, "button1"); // O btnGuardar
                if (btn != null) EstiloBotonLoginBlanco((Button)btn);
            }

            form.Refresh();
        }

        

        public static void SincronizarHover(Button boton, PictureBox icono)
        {
            // Evento cuando el ratón ENTRA en cualquiera de los dos
            EventHandler mouseEnter = (sender, e) =>
            {
                boton.BackColor = ColorHoverMenu;
                icono.BackColor = ColorHoverMenu;
            };

            // Evento cuando el ratón SALE de cualquiera de los dos
            EventHandler mouseLeave = (sender, e) =>
            {
                // Truco: Comprobamos si el ratón sigue sobre ALGUNO de los dos controles.
                // Esto evita que el color parpadee si mueves el ratón del icono al texto o viceversa.
                Point pt = Control.MousePosition;
                bool sobreBoton = boton.RectangleToScreen(boton.ClientRectangle).Contains(pt);
                bool sobreIcono = icono.RectangleToScreen(icono.ClientRectangle).Contains(pt);

                // Solo si el ratón ha salido de AMBOS, reseteamos el color a transparente.
                if (!sobreBoton && !sobreIcono)
                {
                    boton.BackColor = Color.Transparent;
                    icono.BackColor = Color.Transparent;
                }
            };

            // Primero quitamos los eventos por seguridad, por si se llama varias veces.
            boton.MouseEnter -= mouseEnter;
            icono.MouseEnter -= mouseEnter;
            boton.MouseLeave -= mouseLeave;
            icono.MouseLeave -= mouseLeave;

            // Asignamos los mismos manejadores de eventos a ambos controles.
            boton.MouseEnter += mouseEnter;
            icono.MouseEnter += mouseEnter;
            boton.MouseLeave += mouseLeave;
            icono.MouseLeave += mouseLeave;
        }

        // --- NUEVO ESTILO "GUAY": BOTÓN REDONDO (CÁPSULA) ---
        public static void EstiloBotonRedondo(Control c)
        {
            if (c is Button btn)
            {
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
                btn.Cursor = Cursors.Hand;

                // Color de Texto: Blanco para que contraste con el fondo azul
                btn.ForeColor = Color.White;

                // Color de Fondo: Azul vibrante (o el color primario)
                btn.BackColor = EsOscuro ? Color.FromArgb(0, 120, 215) : Color.FromArgb(0, 90, 158);

                // REDONDEO MÁXIMO (Para que parezca una pastilla/cápsula)
                // Usamos la altura del botón para calcular el radio perfecto
                Redondear(btn, btn.Height);

                // Eventos de Hover específicos para este botón
                btn.MouseEnter -= HoverBotonRedondoEnter;
                btn.MouseLeave -= HoverBotonRedondoLeave;
                btn.MouseEnter += HoverBotonRedondoEnter;
                btn.MouseLeave += HoverBotonRedondoLeave;
            }
        }

        private static void HoverBotonRedondoEnter(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            // Al pasar el ratón, se pone un azul más brillante/claro
            btn.BackColor = Color.FromArgb(60, 160, 255);
        }

        private static void HoverBotonRedondoLeave(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            // Al salir, vuelve al color original
            btn.BackColor = EsOscuro ? Color.FromArgb(0, 120, 215) : Color.FromArgb(0, 90, 158);
        }

        private static void SincronizarHover(Button btn, PictureBox icon, Panel barra)
        {
            if (btn == null || icon == null) return;

            EventHandler onEnter = (s, e) => {
                Color color = EsOscuro ? Hover_Dark : Hover_Light;
                btn.BackColor = color;
                icon.BackColor = color;
            };

            EventHandler onLeave = (s, e) => {
                // Verificamos si el ratón sigue sobre ALGUNO de los elementos del grupo
                Point p = Control.MousePosition;
                bool enBtn = btn.RectangleToScreen(btn.ClientRectangle).Contains(p);
                bool enIcon = icon.RectangleToScreen(icon.ClientRectangle).Contains(p);

                // Si NO está ni en el botón NI en el icono, entonces limpiamos
                if (!enBtn && !enIcon)
                {
                    btn.BackColor = Color.Transparent;
                    icon.BackColor = Color.Transparent;
                }
            };

            // Aplicar eventos
            btn.MouseEnter -= onEnter; icon.MouseEnter -= onEnter;
            btn.MouseLeave -= onLeave; icon.MouseLeave -= onLeave;

            btn.MouseEnter += onEnter; icon.MouseEnter += onEnter;
            btn.MouseLeave += onLeave; icon.MouseLeave += onLeave;
        }

        public static void EstiloPanelHover(Control c)
        {
            if (c is Panel p)
            {
                p.BackColor = Color.Transparent;

                // Texto: Si está desactivado gris, si no color del tema
                p.ForeColor = (!p.Enabled) ? (EsOscuro ? Disabled_Texto_Dark : Disabled_Texto_Light)
                                           : (EsOscuro ? Dark_Texto : Light_Texto);

                // Eventos compartidos
                EventHandler onEnter = (s, e) => {
                    if (p.Enabled) p.BackColor = EsOscuro ? Hover_Dark : Hover_Light;
                };

                EventHandler onLeave = (s, e) => {
                    // Solo quitamos el color si el ratón sale REALMENTE del panel
                    if (!p.ClientRectangle.Contains(p.PointToClient(Cursor.Position)))
                    {
                        p.BackColor = Color.Transparent;
                    }
                };

                // Limpieza y Asignación al PANEL
                p.MouseEnter -= onEnter; p.MouseLeave -= onLeave;
                p.MouseEnter += onEnter; p.MouseLeave += onLeave;

                // Asignación a los HIJOS (Para que no corten el efecto)
                foreach (Control child in p.Controls)
                {
                    child.MouseEnter -= onEnter; child.MouseLeave -= onLeave;
                    child.MouseEnter += onEnter; child.MouseLeave += onLeave;

                    // Si es botón, le quitamos su propio brillo
                    if (child is Button b)
                    {
                        b.FlatAppearance.MouseOverBackColor = Color.Transparent;
                        b.FlatAppearance.MouseDownBackColor = Color.Transparent;
                    }
                    // Si es label, que ignore el ratón (opcional, pero ayuda)
                    // if (child is Label) child.BackColor = Color.Transparent; 
                }
            }
        }

        public static void EstiloPanelMenu(Control c)
        {
            if (c is Panel p)
            {
                p.BackColor = Color.Transparent;

                // Color del texto base (gris si desactivado, normal si activo)
                p.ForeColor = (!p.Enabled) ? (EsOscuro ? Disabled_Texto_Dark : Disabled_Texto_Light)
                                           : (EsOscuro ? Dark_Texto : Light_Texto);

                // 1. Limpiamos eventos previos para no acumularlos si cambiamos de tema
                p.MouseEnter -= EventoHoverEnter;
                p.MouseLeave -= EventoHoverLeave;

                // 2. Añadimos eventos al PANEL (Padre)
                p.MouseEnter += EventoHoverEnter;
                p.MouseLeave += EventoHoverLeave;

                // 3. Añadimos eventos a TODOS LOS HIJOS
                // Esto hace que si tocas el botón o el icono, el panel de fondo también se ilumine
                foreach (Control child in p.Controls)
                {
                    // Limpieza previa
                    child.MouseEnter -= EventoHoverEnter;
                    child.MouseLeave -= EventoHoverLeave;

                    // Suscripción
                    child.MouseEnter += EventoHoverEnter;
                    child.MouseLeave += EventoHoverLeave;

                    // Si el hijo es un botón, le quitamos su propio efecto hover 
                    // para que no choque con el del panel
                    if (child is Button b)
                    {
                        b.FlatAppearance.MouseOverBackColor = Color.Transparent;
                        b.FlatAppearance.MouseDownBackColor = Color.Transparent;
                    }
                }
            }
        }

        private static void EventoHoverEnter(object sender, EventArgs e)
        {
            Control c = (Control)sender;
            // Identificamos quién es el panel contenedor (si el sender es un botón, cogemos su padre)
            Panel p = (c is Panel) ? (Panel)c : (Panel)c.Parent;

            if (p != null && p.Enabled)
            {
                p.BackColor = EsOscuro ? Hover_Dark : Hover_Light;
            }
        }



        private static void EventoHoverLeave(object sender, EventArgs e)
        {
            Control c = (Control)sender;
            Panel p = (c is Panel) ? (Panel)c : (Panel)c.Parent;

            if (p != null)
            {
                // TRUCO: Solo quitamos el color si el ratón se ha salido DE VERDAD del panel.
                // Si movemos el ratón del botón al icono, técnicamente salimos del botón, 
                // pero seguimos dentro del panel, así que no cambiamos el color.
                if (!p.ClientRectangle.Contains(p.PointToClient(Cursor.Position)))
                {
                    p.BackColor = Color.Transparent;
                }
            }
        }

        private static void AplicarTemaManteHosApp(Form f)
        {
            // 1. Estructura
            EstiloPanelLateral(Buscar(f, "panelBotones"));
            EstiloPanelLateral(Buscar(f, "panel3"));
            EstiloPanelLateral(Buscar(f, "panelVentana"));

            // 2. MENÚ LATERAL (Texto Blanco y Hover Sincronizado)
            EstiloBotonMenuLateral(Buscar(f, "btnEmpleados"));
            EstiloBotonMenuLateral(Buscar(f, "btnIncidencia"));
            EstiloBotonMenuLateral(Buscar(f, "btnOrdenesTrabajo"));
            EstiloBotonMenuLateral(Buscar(f, "btnCambiarTema"));

            EstiloIconoMenu(Buscar(f, "iconEmpleados"));
            EstiloIconoMenu(Buscar(f, "iconIncidencias"));
            EstiloIconoMenu(Buscar(f, "iconOrdenesTrabajo"));
            EstiloIconoMenu(Buscar(f, "iconCambiarTema"));

            // Sincronización del Hover Lateral
            SincronizarHover((Button)Buscar(f, "btnEmpleados"), (PictureBox)Buscar(f, "iconEmpleados"), (Panel)Buscar(f, "panelBlueEmpleados"));
            SincronizarHover((Button)Buscar(f, "btnIncidencia"), (PictureBox)Buscar(f, "iconIncidencias"), (Panel)Buscar(f, "panelBlueIncidencia"));
            SincronizarHover((Button)Buscar(f, "btnOrdenesTrabajo"), (PictureBox)Buscar(f, "iconOrdenesTrabajo"), (Panel)Buscar(f, "panelBlueOrdenTrabajo"));
            SincronizarHover((Button)Buscar(f, "btnCambiarTema"), (PictureBox)Buscar(f, "iconCambiarTema"), (Panel)Buscar(f, "panelBlueCambiarTema"));

            // 3. PANELES DE SESIÓN (LOGIN/LOGOUT) -> AHORA USAN HOVER DE PANEL
            // Esto hará que todo el recuadro cambie de color al pasar el ratón
            EstiloPanelHover(Buscar(f, "panelLoginIniciarSesion"));
            EstiloPanelHover(Buscar(f, "panelLoginCerrarSesion"));

            // Paneles Centrales (Tarjetas estáticas con fondo)
            EstiloPanelTarjeta(Buscar(f, "panelInformarIncidencia"));
            EstiloPanelTarjeta(Buscar(f, "panelRevisarIncidencia"));
            EstiloPanelTarjeta(Buscar(f, "panelOrdenesTrabajoAsignarTrabajo"));
            EstiloPanelTarjeta(Buscar(f, "panelOrdenesTrabajoCerrar"));

            // 4. Botones
            EstiloBotonTransparente(Buscar(f, "btnLoginIniciarSesion"));
            EstiloBotonTransparente(Buscar(f, "btnLoginCerrarSesion"));

            EstiloBotonTransparente(Buscar(f, "btnInformarIncidencia"));
            EstiloBotonTransparente(Buscar(f, "btnRevisar"));
            EstiloBotonTransparente(Buscar(f, "btnAsignarTrabajo"));
            EstiloBotonTransparente(Buscar(f, "btnTrabajoCerrar"));
            EstiloBotonTransparente(Buscar(f, "button4"));
            EstiloBotonTransparente(Buscar(f, "button5"));

            // Botón Título
            EstiloBotonTitulo(Buscar(f, "button1"));

            // 5. Labels
            EstiloLabel(Buscar(f, "labelIniciarSesion"), true);
            EstiloLabel(Buscar(f, "labelCerrarSesion"), true);
            EstiloLabel(Buscar(f, "labelInformarIncidencia"), true);
            EstiloLabel(Buscar(f, "labelRevisarIncidencia"), true);
            EstiloLabel(Buscar(f, "labelAsignarTrabajo"), true);
            EstiloLabel(Buscar(f, "label5"), true);
            EstiloLabel(Buscar(f, "label7"), true);
            EstiloLabel(Buscar(f, "Cerrar"), false);
            EstiloLabel(Buscar(f, "label9"), true);

            //Control lblUser = Buscar(f, "userName");
            //if (lblUser != null)
            //{
            //    lblUser.BackColor = Color.Transparent;
            //    lblUser.ForeColor = Color.White;
            //}

            // 6. Barras Azules Fijas
            Color azul = Color.DeepSkyBlue;
            ConfigurarPanelAzul(Buscar(f, "panelBlueEmpleados"), azul);
            ConfigurarPanelAzul(Buscar(f, "panelBlueIncidencia"), azul);
            ConfigurarPanelAzul(Buscar(f, "panelBlueOrdenTrabajo"), azul);
            ConfigurarPanelAzul(Buscar(f, "panelBlueCambiarTema"), azul);
        }

        // =========================================================
        // 3. MÉTODOS DE ESTILO INDIVIDUALES (CORREGIDOS)
        // =========================================================

        private static void EstiloFormulario(Form form)
        {
            form.BackColor = EsOscuro ? Dark_Fondo : Light_Fondo;
            form.ForeColor = EsOscuro ? Dark_Texto : Light_Texto;
        }

        private static void ConfigurarPanelAzul(Control c, Color color)
        {
            if (c != null) c.BackColor = color;
        }

        private static void EstiloBotonMenu(Control c)
        {
            if (c is Button btn)
            {
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
                btn.BackColor = Color.Transparent;

                if (!btn.Enabled)
                {
                    // Gris si está desactivado
                    btn.ForeColor = Disabled_Texto;
                    btn.Cursor = Cursors.Default;
                }
                else
                {
                    btn.ForeColor = Color.White;
                    btn.Cursor = Cursors.Hand;
                }
            }
        }
        public static void EstiloBotonTransparente(Control c)
        {
            if (c is Button btn)
            {
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
                btn.BackColor = Color.Transparent;

                if (!btn.Enabled)
                {
                    // --- ESTADO DESACTIVADO ---
                    // Texto gris
                    btn.ForeColor = EsOscuro ? Disabled_Texto_Dark : Disabled_Texto_Light;
                    btn.Cursor = Cursors.Default;

                    // Quitamos el efecto hover
                    btn.FlatAppearance.MouseOverBackColor = Color.Transparent;
                    btn.FlatAppearance.MouseDownBackColor = Color.Transparent;

                    // AÑADIMOS EL VELO GRIS (Overlay)
                    // Primero restamos para no acumular eventos si se llama varias veces
                    btn.Paint -= PintarOverlayDeshabilitado;
                    btn.Paint += PintarOverlayDeshabilitado;
                }
                else
                {
                    // --- ESTADO ACTIVADO ---
                    // Texto normal del tema
                    btn.ForeColor = EsOscuro ? Dark_Texto : Light_Texto;
                    btn.Cursor = Cursors.Hand;

                    // Efecto Hover Sutil (Blanco suave en oscuro / Negro suave en claro)
                    btn.FlatAppearance.MouseOverBackColor = EsOscuro ?
                        Color.FromArgb(30, 255, 255, 255) :
                        Color.FromArgb(20, 0, 0, 0);

                    // QUITAMOS EL VELO GRIS
                    btn.Paint -= PintarOverlayDeshabilitado;
                }

                // Forzamos el repintado inmediato
                btn.Invalidate();
            }
        }

        // Método auxiliar para dibujar un cuadrado semitransparente encima
        private static void PintarOverlayDeshabilitado(object sender, PaintEventArgs e)
        {
            Control c = sender as Control;
            if (c != null)
            {
                // Color del velo (Gris semitransparente)
                // Alpha 150 = bastante visible para apagar el icono de fondo
                Color overlay = EsOscuro ?
                    Color.FromArgb(150, 40, 40, 40) :   // Gris oscuro
                    Color.FromArgb(150, 200, 200, 200); // Gris claro

                using (SolidBrush b = new SolidBrush(overlay))
                {
                    e.Graphics.FillRectangle(b, c.ClientRectangle);
                }
            }
        }

        private static void EstiloBotonPrimario(Control c)
        {
            if (c is Button btn)
            {
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;

                if (!btn.Enabled)
                {
                    btn.BackColor = EsOscuro ? Dark_Disabled_Fondo : Light_Disabled_Fondo;
                    btn.ForeColor = Disabled_Texto;
                    btn.Cursor = Cursors.Default;
                }
                else
                {
                    btn.BackColor = EsOscuro ? Dark_BtnPrim : Light_BtnPrim;
                    btn.ForeColor = Color.White;
                    btn.Cursor = Cursors.Hand;
                }
                Redondear(btn, 10);
            }
        }



        private static void EstiloPanelLateral(Control c)
        {
            if (c == null) return;
            c.BackColor = EsOscuro ? Dark_PanelLat : Light_PanelLat;
            c.ForeColor = EsOscuro ? Dark_Texto : Light_Texto;
        }

        public static void EstiloPanelTransparente(Control c)
        {
            if (c == null) return;
            c.BackColor = Color.Transparent;
            // Si está desactivado, texto gris. Si no, color del tema.
            c.ForeColor = (!c.Enabled) ? Disabled_Texto : (EsOscuro ? Dark_Texto : Light_Texto);
        }

        private static void EstiloPanelTarjeta(Control c)
        {
            if (c == null) return;

            if (!c.Enabled)
            {
                c.BackColor = EsOscuro ? Dark_Disabled_Fondo : Light_Disabled_Fondo;
                c.ForeColor = Disabled_Texto;
            }
            else
            {
                c.BackColor = EsOscuro ? Dark_PanelCard : Light_PanelCard;
                c.ForeColor = EsOscuro ? Dark_Texto : Light_Texto;
            }
        }

        // --- 1. MENÚ LATERAL (CORREGIDO PARA MODO CLARO) ---
        private static void EstiloBotonMenuLateral(Control c)
        {
            if (c is Button btn)
            {
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
                btn.BackColor = Color.Transparent;

                if (!btn.Enabled)
                {
                    btn.ForeColor = Disabled_Texto; // Gris si desactivado
                    btn.Cursor = Cursors.Default;
                }
                else
                {
                    // AQUÍ ESTÁ EL CAMBIO:
                    // Si es oscuro -> Blanco. Si es claro -> Negro (Light_Texto)
                    btn.ForeColor = EsOscuro ? Color.White : Light_Texto;
                    btn.Cursor = Cursors.Hand;
                }
            }
        }

        private static void EstiloBotonTitulo(Control c)
        {
            if (c is Button btn)
            {
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;

                // --- CORRECCIÓN DEL FONDO ---
                // Si es Oscuro -> Transparente (se ve el panel oscuro de fondo).
                // Si es Claro -> Color #E6E6E6 (230, 230, 230) para tapar lo de atrás.
                btn.BackColor = EsOscuro ? Color.Transparent : Color.FromArgb(230, 230, 230);

                // --- COLOR DEL TEXTO (Dinámico para que se lea) ---
                // Oscuro -> Blanco
                // Claro -> Gris oscuro (para que se lea sobre el fondo gris claro)
                btn.ForeColor = EsOscuro ? Color.White : Color.FromArgb(30, 30, 30);

                btn.Cursor = Cursors.Hand;
                btn.FlatAppearance.MouseOverBackColor = Color.Transparent;
                btn.FlatAppearance.MouseDownBackColor = Color.Transparent;

                // Suscripción al evento de pintado forzado (para el texto nítido)
                btn.Paint -= PintarTextoTituloForzado;
                btn.Paint += PintarTextoTituloForzado;

                // Forzar redibujado inmediato para aplicar el cambio de fondo
                btn.Invalidate();
            }
        }

        private static void PintarTextoTituloForzado(object sender, PaintEventArgs e)
        {
            Button btn = (Button)sender;

            // Solo intervenimos si el botón está DESACTIVADO (Enabled == false)
            // porque Windows por defecto lo pinta gris claro ilegible.
            if (!btn.Enabled)
            {
                // Configuración para centrar el texto perfectamente
                TextFormatFlags flags = TextFormatFlags.HorizontalCenter |
                                        TextFormatFlags.VerticalCenter |
                                        TextFormatFlags.SingleLine;

                // 4. ELEGIMOS EL COLOR SEGÚN EL TEMA ACTUAL
                // Aquí es donde ocurría tu error: antes forzábamos blanco siempre.
                Color colorTexto = EsOscuro ? Color.White : Color.FromArgb(30, 30, 30);

                // Pintamos el texto manualmente con el color correcto
                TextRenderer.DrawText(e.Graphics, btn.Text, btn.Font, btn.ClientRectangle, colorTexto, flags);
            }
        }

        // --- 3. BOTONES CENTRALES ---
        public static void EstiloBotonCentral(Control c)
        {
            if (c is Button btn)
            {
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
                btn.BackColor = Color.Transparent;

                if (!btn.Enabled)
                {
                    btn.ForeColor = Disabled_Texto;
                    btn.Cursor = Cursors.Default;
                    btn.Paint -= PintarOverlayDeshabilitado;
                    btn.Paint += PintarOverlayDeshabilitado;
                    btn.FlatAppearance.MouseOverBackColor = Color.Transparent;
                }
                else
                {
                    // Usa el color de texto del tema (Blanco o Negro)
                    btn.ForeColor = EsOscuro ? Dark_Texto : Light_Texto;
                    btn.Cursor = Cursors.Hand;
                    btn.Paint -= PintarOverlayDeshabilitado;
                    btn.FlatAppearance.MouseOverBackColor = EsOscuro ? Color.FromArgb(30, 255, 255, 255) : Color.FromArgb(20, 0, 0, 0);
                }
                btn.Invalidate();
            }
        }

        // --- UTILIDADES ---
        public static void EstiloIconoMenu(Control c)
        {
            if (c is PictureBox pb)
            {
                pb.BackColor = Color.Transparent;
                if (!pb.Enabled)
                {
                    pb.Paint -= PintarOverlayDeshabilitado;
                    pb.Paint += PintarOverlayDeshabilitado;
                }
                else
                {
                    pb.Paint -= PintarOverlayDeshabilitado;
                }
                pb.Invalidate();
            }
        }

        public static void EstiloIcono(Control c)
        {
            if (c is PictureBox pb)
            {
                pb.BackColor = Color.Transparent;
                if (!pb.Enabled)
                {
                    pb.Paint -= PintarOverlayDeshabilitado;
                    pb.Paint += PintarOverlayDeshabilitado;
                }
                else
                {
                    pb.Paint -= PintarOverlayDeshabilitado;
                }
                pb.Invalidate();
            }
        }

        private static void EstiloLabel(Control c, bool esTitulo)
        {
            if (c is Label lbl)
            {
                lbl.BackColor = Color.Transparent;
                lbl.ForeColor = (!lbl.Enabled) ? Disabled_Texto : (EsOscuro ? Dark_Texto : Light_Texto);
            }
        }

        public static void EstiloBotonLoginBlanco(Button btn)
        {
            if (btn == null) return;

            // 1. Configuración básica
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 5;
            btn.BackColor = Color.White;
            btn.ForeColor = Color.FromArgb(0, 120, 215);
            btn.Cursor = Cursors.Hand;

            // 2. Aplicar redondeo inicial
            Redondear(btn, btn.Height);

            // 3. Evento de redimensionado (CRÍTICO)
            btn.SizeChanged -= EventoRedondearAlCambiarTamano;
            btn.SizeChanged += EventoRedondearAlCambiarTamano;

            // 4. NUEVO: Forzar invalidación para que se pinte ya
            btn.Invalidate();
        }

        private static void EventoRedondearAlCambiarTamano(object sender, EventArgs e)
        {
            Control c = (Control)sender;
            Redondear(c, c.Height);
        }

        // --- BÚSQUEDA Y DLLs ---
        private static Control Buscar(Control padre, string nombre)
        {
            if (padre.Name == nombre) return padre;
            foreach (Control c in padre.Controls)
            {
                if (c.Name == nombre) return c;
                Control r = Buscar(c, nombre);
                if (r != null) return r;
            }
            return null;
        }

        [DllImport("Gdi32.dll", EntryPoint = "CreateRoundRectRgn")]
        private static extern IntPtr CreateRoundRectRgn(int nLeft, int nTop, int nRight, int nBottom, int nWidthEllipse, int nHeightEllipse);
        [DllImport("user32.dll", EntryPoint = "ReleaseCapture")]
        private static extern void ReleaseCapture();
        [DllImport("user32.dll", EntryPoint = "SendMessage")]
        private static extern void SendMessage(IntPtr hWnd, int wMsg, int wParam, int lParam);



        public static void Redondear(Control c, int radio)
        {
            if (c == null) return;

            // Creamos la ruta (la forma) del borde redondeado
            GraphicsPath path = new GraphicsPath();

            // Medidas para las curvas
            int d = radio;

            // Dibujamos las 4 esquinas
            path.AddArc(0, 0, d, d, 180, 90);                         // Arriba-Izquierda
            path.AddArc(c.Width - d, 0, d, d, 270, 90);               // Arriba-Derecha
            path.AddArc(c.Width - d, c.Height - d, d, d, 0, 90);      // Abajo-Derecha
            path.AddArc(0, c.Height - d, d, d, 90, 90);               // Abajo-Izquierda

            path.CloseFigure();

            // Aplicamos el recorte al control
            c.Region = new Region(path);
        }

        public static void HabilitarArrastre(Control control, Form form)
        {
            if (control != null)
            {
                control.MouseDown += (s, e) => {
                    if (e.Button == MouseButtons.Left) { ReleaseCapture(); SendMessage(form.Handle, 0xA1, 0x2, 0); }
                };
            }
        }
        public static void HabilitarArrastre(Form form) { HabilitarArrastre(form, form); }
    }
}