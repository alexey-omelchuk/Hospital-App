using ManteHos.Services;
using ManteHos.Entities;
using System;
using System.Linq;
using System.Windows.Forms;
using System.Collections.Generic;

namespace ManteHos.GUI
{
    public partial class ManagePartsForm : ManteHosFormBase
    {
        private BindingSource _bindingSource = new BindingSource();
        private List<Part> _listaOriginal = new List<Part>();

        public ManagePartsForm()
        {
            InitializeComponent();
        }

        public ManagePartsForm(IManteHosService service) : base(service)
        {
            InitializeComponent();
            Estilos2.Aplicar(this);
        }

        private void ManagePartsForm_Load(object sender, EventArgs e)
        {
            CargarDatos();
        }

        private void CargarDatos()
        {
            try
            {
                _listaOriginal = _service.GetAllParts().ToList();

                // usamos un BindingSource intermedio para facilitar el filtrado posterior sin volver a consultar a BD
                _bindingSource.DataSource = _listaOriginal;
                gridParts.DataSource = _bindingSource;

                // ajuste manual de columnas: Ocultamos IDs internos y formateamos la moneda
                if (gridParts.Columns.Contains("Id")) gridParts.Columns["Id"].Visible = false;
                if (gridParts.Columns.Contains("UsedParts")) gridParts.Columns["UsedParts"].Visible = false;

                if (gridParts.Columns.Contains("Description"))
                {
                    gridParts.Columns["Description"].HeaderText = "Descripción";
                    gridParts.Columns["Description"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                }
                if (gridParts.Columns.Contains("UnitPrice"))
                {
                    gridParts.Columns["UnitPrice"].HeaderText = "Precio (€)";
                    gridParts.Columns["UnitPrice"].DefaultCellStyle.Format = "C2";
                    gridParts.Columns["UnitPrice"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar inventario: " + ex.Message);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            CargarDatos();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            // casteamos el sender de forma segura para obtener el texto del buscador
            TextBox txt = sender as TextBox;
            if (txt == null || _listaOriginal == null) return;

            string filtro = txt.Text.ToLower();

        }
    }
}