using ManteHos.Entities;
using ManteHos.Services;
using System;
using System.Linq;
using System.Windows.Forms;

namespace ManteHos.GUI
{
    public partial class CloseWorkOrderChooseIdForm : ManteHosFormBase
    {
        public CloseWorkOrderChooseIdForm()
        {
            InitializeComponent();
        }

        // constructor que recibe el servicio y aplica nuestros estilos personalizados
        public CloseWorkOrderChooseIdForm(IManteHosService service) : base(service)
        {
            InitializeComponent();
            Estilos2.Aplicar(this);
        }

        // al cargar el formulario, preparamos la interfaz
        private void AssignWorkOrderForm_Load(object sender, EventArgs e)
        {
            // nos aseguramos de que el boton este visible pero desactivado al principio
            btnAddOperator.Visible = true;
            btnAddOperator.Enabled = false; // desactivado hasta seleccionar

            // cargamos los datos de la base de datos
            CargarDatos();
        }

        private void CargarDatos()
        {
            try
            {
                // obtenemos todas las ordenes que estan pendientes de trabajar
                var lista = _service.GetPendingWorkOrders().ToList();

                // limpiamos y reasignamos para refrescar la tabla
                gridIncidents.DataSource = null;
                gridIncidents.DataSource = lista;

                // configuramos la tabla para que se vea bonita y solo muestre lo necesario
                ConfigurarGridSoloId();

                // si hay datos, seleccionamos el primero automaticamente para facilitar la vida al usuario
                if (gridIncidents.Rows.Count > 0)
                {
                    // si falla la carga, avisamos y cerramos para no dejar la pantalla rota
                    gridIncidents.Rows[0].Selected = true;
                    btnAddOperator.Enabled = true;
                }
            }
            catch (ServiceException) // quitamos la variable para que no de aviso
            {
                // si falla la carga, avisamos y cerramos para no dejar la pantalla rota
                MessageBox.Show("Error al cargar datos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }
        }

        private void ConfigurarGridSoloId()
        {
            // desactivamos la generacion automatica para tener control total
            gridIncidents.AutoGenerateColumns = false;

            // ocultamos todo primero
            foreach (DataGridViewColumn col in gridIncidents.Columns) col.Visible = false;

            // solo nos interesa mostrar el id de la orden
            if (gridIncidents.Columns.Contains("Id"))
            {
                var colId = gridIncidents.Columns["Id"];
                colId.Visible = true;
                colId.HeaderText = "ID Orden Trabajo";
                colId.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                colId.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                colId.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            // ajustes visuales generales
            gridIncidents.RowHeadersVisible = false;
            gridIncidents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridIncidents.MultiSelect = false;
        }

        // cuando el usuario cambia de fila, activamos o desactivamos el boton segun corresponda
        private void gridIncidents_SelectionChanged(object sender, EventArgs e)
        {
            btnAddOperator.Enabled = (gridIncidents.SelectedRows.Count > 0);
        }

        // boton para procesar la orden seleccionada (aunque se llame addoperator, aqui hace funcion de 'siguiente')
        private void btnAddOperator_Click(object sender, EventArgs e)
        {
            // seguridad por si acaso no hay nada seleccionado
            if (gridIncidents.SelectedRows.Count == 0) return;

            // obtenemos el objeto completo de la fila
            WorkOrder seleccionada = (WorkOrder)gridIncidents.SelectedRows[0].DataBoundItem;

            // abrimos el siguiente formulario pasandole el id de la orden
            CloseWorkOrderForm siguienteForm = new CloseWorkOrderForm(_service, seleccionada.Id);

            // ocultamos este formulario mientras el usuario trabaja en el otro
            this.Hide();
            siguienteForm.ShowDialog();
            this.Show();

            // al volver, recargamos por si la orden ya se cerro y debe desaparecer de la lista
            CargarDatos();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

      
    }
}