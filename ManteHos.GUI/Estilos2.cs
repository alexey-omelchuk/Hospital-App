using System;
using System.Drawing;
using System.Windows.Forms;

namespace ManteHos.GUI
{
    public static class Estilos2
    {
        private static readonly string NombreFuente = "Century Gothic";

        // COLORES AZULES (Corporativos)
        private static readonly Color AzulPrincipal = Color.FromArgb(0, 122, 204);
        private static readonly Color AzulCabecera = Color.FromArgb(0, 70, 140);
        private static readonly Color AzulHover = Color.FromArgb(60, 160, 255);

        // COLORES ROJOS (Acciones de Cerrar/Cancelar/Borrar)
        private static readonly Color RojoPrincipal = Color.Red;
        private static readonly Color RojoHover = Color.DarkRed;     // <--- TU PETICIÓN
        private static readonly Color RojoClick = Color.Maroon;

        // MODO CLARO/OSCURO
        private static readonly Color Light_FondoForm = Color.FromArgb(225, 225, 225);
        private static readonly Color Light_Texto = Color.Black;
        private static readonly Color Light_InputFondo = Color.White;
        private static readonly Color Light_InputReadOnly = Color.White;
        private static readonly Color Light_TextoReadOnly = Color.FromArgb(64, 64, 64);
        private static readonly Color Light_GridSeleccion = Color.FromArgb(0, 90, 160); 
        private static readonly Color Dark_FondoForm = Color.FromArgb(30, 30, 30);
        private static readonly Color Dark_Texto = Color.White;
        private static readonly Color Dark_InputFondo = Color.FromArgb(60, 60, 65);
        private static readonly Color Dark_InputReadOnly = Color.FromArgb(45, 45, 48);
        private static readonly Color Dark_GridFondo = Color.FromArgb(45, 45, 48);
        private static readonly Color Dark_GridSeleccion = Color.FromArgb(0, 210, 255);

        public static void Aplicar(Form form)
        {
            bool esOscuro = Estilos.EsOscuro;
            form.BackColor = esOscuro ? Dark_FondoForm : Light_FondoForm;
            form.ForeColor = esOscuro ? Dark_Texto : Light_Texto;
            form.Font = new Font(NombreFuente, 9F, FontStyle.Bold);
            EstilarControlesRecursivo(form.Controls, esOscuro);
        }

        private static void EstilarControlesRecursivo(Control.ControlCollection controles, bool esOscuro)
        {
            foreach (Control c in controles)
            {
                if (c is Button btn)
                {
                    // 1. BOTONES ROJOS (Cancelar, Cerrar, Borrar)
                    if (btn.Name == "btnRemoveOperator" ||
                        btn.Name == "btnClose" ||
                        btn.Name == "btnCancel" ||
                        btn.Name == "btnCloserOrder")
                    {
                        EstilarBotonRojo(btn);
                    }
                    // 2. BOTONES TIPO CABECERA (Descripción, Dpto)
                    else if (btn.Name == "btnDescripcion" || btn.Name == "btnDepartamento")
                    {
                        EstilarBotonComoCabecera(btn);
                    }
                    // 3. RESTO DE BOTONES (Azules)
                    else
                    {
                        EstilarBotonAzul(btn);
                    }
                }
                else if (c is DataGridView grid) EstilarGrid(grid, esOscuro);
                else if (c is Label lbl)
                {
                    lbl.ForeColor = esOscuro ? Dark_Texto : Light_Texto;
                    lbl.Font = new Font(NombreFuente, lbl.Font.Size, FontStyle.Bold);
                    lbl.BackColor = Color.Transparent;
                }
                else if (c is TextBox txt) EstilarTextBox(txt, esOscuro);
                else if (c is ComboBox combo) EstilarComboBox(combo, esOscuro);
                else if (c is DateTimePicker dtp) EstilarDateTimePicker(dtp, esOscuro);
                else if (c is Panel || c is GroupBox)
                {
                    c.BackColor = Color.Transparent;
                    c.ForeColor = esOscuro ? Dark_Texto : Light_Texto;
                    c.Font = new Font(NombreFuente, c.Font.Size, FontStyle.Bold);
                    EstilarControlesRecursivo(c.Controls, esOscuro);
                }
            }
        }

        // --- NUEVA FUNCIÓN: BOTÓN ROJO ---
        public static void EstilarBotonRojo(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Cursor = Cursors.Hand;

            // Colores
            btn.BackColor = RojoPrincipal;
            btn.ForeColor = Color.White;
            btn.Font = new Font(NombreFuente, 10F, FontStyle.Bold);

            // Hover Automático (Sin eventos manuales para evitar parpadeos)
            btn.FlatAppearance.MouseOverBackColor = RojoHover;
            btn.FlatAppearance.MouseDownBackColor = RojoClick;

            // Limpieza de eventos antiguos por si acaso
            btn.MouseEnter -= EventoHoverEnter;
            btn.MouseLeave -= EventoHoverLeave;
        }

        public static void EstilarBotonAzul(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Cursor = Cursors.Hand;
            btn.BackColor = AzulPrincipal;
            btn.ForeColor = Color.White;
            btn.Font = new Font(NombreFuente, 10F, FontStyle.Bold);

            btn.MouseEnter -= EventoHoverEnter;
            btn.MouseLeave -= EventoHoverLeave;
            btn.MouseEnter += EventoHoverEnter;
            btn.MouseLeave += EventoHoverLeave;
        }

        public static void EstilarBotonComoCabecera(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = AzulCabecera;
            btn.ForeColor = Color.White;
            btn.Font = new Font(NombreFuente, 10F, FontStyle.Bold);
            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.Padding = new Padding(5, 0, 0, 0);
            btn.FlatAppearance.MouseOverBackColor = AzulCabecera;
            btn.FlatAppearance.MouseDownBackColor = AzulCabecera;
            btn.MouseEnter -= EventoHoverEnter;
            btn.MouseLeave -= EventoHoverLeave;
        }

        // --- Eventos solo para botones AZULES ---
        private static void EventoHoverEnter(object sender, EventArgs e) { ((Button)sender).BackColor = AzulHover; }
        private static void EventoHoverLeave(object sender, EventArgs e) { ((Button)sender).BackColor = AzulPrincipal; }

        public static void EstilarTextBox(TextBox txt, bool esOscuro)
        {
            txt.BorderStyle = BorderStyle.FixedSingle;
            txt.Font = new Font(NombreFuente, 10F, FontStyle.Bold);

            if (txt.ReadOnly)
            {
                txt.BackColor = esOscuro ? Dark_InputReadOnly : Light_InputReadOnly;
                txt.ForeColor = esOscuro ? Color.LightGray : Light_TextoReadOnly;
                txt.Cursor = Cursors.Default;
            }
            else
            {
                txt.BackColor = esOscuro ? Dark_InputFondo : Light_InputFondo;
                txt.ForeColor = esOscuro ? Dark_Texto : Light_Texto;
            }
        }

        // Resto de funciones (Grid, Combo, DateTime) se mantienen igual que la última versión buena
        public static void EstilarGrid(DataGridView grid, bool esOscuro)
        {
            grid.BorderStyle = BorderStyle.None;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.EnableHeadersVisualStyles = false;
            grid.ScrollBars = ScrollBars.Both;
            grid.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            Color fondoBase = esOscuro ? Dark_FondoForm : Light_FondoForm;
            Color fondoFilas = esOscuro ? Dark_GridFondo : Light_InputFondo;
            Color texto = esOscuro ? Dark_Texto : Light_Texto;
            Color seleccion = esOscuro ? Dark_GridSeleccion : Light_GridSeleccion;
            Color textoSeleccion = esOscuro ? Color.Black : Color.White;
            Color gridLines = esOscuro ? Color.FromArgb(80, 80, 80) : Color.FromArgb(200, 200, 200);

            grid.BackgroundColor = fondoBase;
            grid.GridColor = gridLines;
            grid.ColumnHeadersDefaultCellStyle.BackColor = AzulCabecera;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font(NombreFuente, 11F, FontStyle.Bold);
            grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            grid.ColumnHeadersHeight = 50;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.DefaultCellStyle.BackColor = fondoFilas;
            grid.DefaultCellStyle.ForeColor = texto;
            grid.DefaultCellStyle.Font = new Font(NombreFuente, 9.5F, FontStyle.Bold);
            grid.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            grid.DefaultCellStyle.SelectionBackColor = seleccion;
            grid.DefaultCellStyle.SelectionForeColor = textoSeleccion;
            grid.DefaultCellStyle.Padding = new Padding(5);
            grid.RowHeadersVisible = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.AllowUserToResizeRows = false;
        }

        public static void EstilarComboBox(ComboBox combo, bool esOscuro)
        {
            combo.FlatStyle = FlatStyle.Flat;
            combo.BackColor = esOscuro ? Dark_InputFondo : Light_InputFondo;
            combo.ForeColor = esOscuro ? Dark_Texto : Light_Texto;
            combo.Font = new Font(NombreFuente, 10F, FontStyle.Bold);
        }

        public static void EstilarDateTimePicker(DateTimePicker dtp, bool esOscuro)
        {
            dtp.Font = new Font(NombreFuente, 10F, FontStyle.Bold);
            dtp.CalendarMonthBackground = esOscuro ? Dark_GridFondo : Color.White;
            dtp.CalendarForeColor = esOscuro ? Dark_Texto : Color.Black;
            dtp.CalendarTitleBackColor = AzulCabecera;
            dtp.CalendarTitleForeColor = Color.White;
            dtp.CalendarTrailingForeColor = Color.Gray;
        }
    }
}