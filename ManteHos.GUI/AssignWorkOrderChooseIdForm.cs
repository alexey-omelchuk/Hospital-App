using ManteHos.Entities;
using ManteHos.Services;
using System;
using System.Linq;
using System.Windows.Forms;
using System.Drawing;

namespace ManteHos.GUI
{
    public partial class AssignWorkOrderChooseIdForm : ManteHosFormBase
    {
        public AssignWorkOrderChooseIdForm()
        {
            InitializeComponent();
        }

        public AssignWorkOrderChooseIdForm(IManteHosService service) : base(service)
        {
            InitializeComponent();
            Estilos2.Aplicar(this);
        }

        private void AssignWorkOrderForm_Load(object sender, EventArgs e)
        {
            
            CargarDatos();
        }

        private void CargarDatos()
        {
            try
            {
                // obtenemos la lista fresca de la base de datos
                var lista = _service.GetAssignableIncidents().ToList();

                // refrescamos el Grid
                gridIncidents.DataSource = null;
                gridIncidents.DataSource = lista;

                ConfigurarGridSoloId();

                // si hay datos, seleccionamos la primera fila por defecto
                if (gridIncidents.Rows.Count > 0)
                {
                    gridIncidents.Rows[0].Selected = true;
                    ActualizarTextoBoton(); 
                    btnAddOperator.Visible = true;
                }
                else
                {
                    //si la lista esta vacia no tiene sentido mostrar el boton de accion
                    btnAddOperator.Visible = false; 
                }
            }
            catch (ServiceException ex)
            {
                MessageBox.Show(ex.Message);
                this.Close();
            }
        }

        private void ConfigurarGridSoloId()
        {
            gridIncidents.AutoGenerateColumns = false;
            foreach (DataGridViewColumn col in gridIncidents.Columns) col.Visible = false;

            //solo mostramos el ID
            if (gridIncidents.Columns.Contains("Id"))
            {
                var colId = gridIncidents.Columns["Id"];
                colId.Visible = true;
                colId.HeaderText = "ID Incidencia";
                colId.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                colId.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                colId.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
            gridIncidents.RowHeadersVisible = false;
            gridIncidents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridIncidents.MultiSelect = false;
        }

        

        private void gridIncidents_SelectionChanged(object sender, EventArgs e)
        {
            ActualizarTextoBoton();
        }

        private void ActualizarTextoBoton()
        {
            if (gridIncidents.SelectedRows.Count == 0) return;

            Incident selected = (Incident)gridIncidents.SelectedRows[0].DataBoundItem;

            if (selected != null)
            {
                if (selected.WorkOrder == null)
                {
                    btnAddOperator.Text = "Crear Orden";
                }
                else
                {
                    btnAddOperator.Text = "Actualizar Orden";
                }
            }
        }

        private void btnAddOperator_Click(object sender, EventArgs e)
        {
            if (gridIncidents.SelectedRows.Count == 0) return;

            Incident seleccionada = (Incident)gridIncidents.SelectedRows[0].DataBoundItem;

            try
            {
                if (seleccionada.WorkOrder == null)
                {
                    DialogResult result = MessageBox.Show(
                        "Esta incidencia NO tiene una Orden de Trabajo asociada.\n¿Desea crear una ahora?",
                        "Crear Orden de Trabajo",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (result == DialogResult.No) return; 

                    _service.CreateWorkOrderIfNotExists(seleccionada.Id);
                }

                // abrimos el formulario para gestionar la orden
                AssignWorkOrderForm siguienteForm = new AssignWorkOrderForm(_service, seleccionada.Id);

                this.Hide();
                DialogResult res = siguienteForm.ShowDialog();

                 
                // al volver mostramos la ventana y recargamos por si cambió el estado de la incidencia
                this.Show();
                CargarDatos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        
        private void crearIncidencia(object sender, EventArgs e)
        {
            AddIncidentForm form = new AddIncidentForm(_service);
            if (form.ShowDialog() == DialogResult.OK)
            {
                CargarDatos();
                MessageBox.Show("Incidencia creada correctamente.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}