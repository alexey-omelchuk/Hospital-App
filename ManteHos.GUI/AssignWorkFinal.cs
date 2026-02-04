using ManteHos.Entities;
using ManteHos.Services;
using System;
using System.Linq;
using System.Windows.Forms;
using System.Drawing;

namespace ManteHos.GUI
{
    public partial class AssignWorkFinal : ManteHosFormBase
    {
        private int _incidentId;

        public AssignWorkFinal()
        {
            InitializeComponent();
        }

        public AssignWorkFinal(IManteHosService service, int incidentId) : base(service)
        {
            InitializeComponent();
            Estilos2.Aplicar(this);
            _incidentId = incidentId;
        }

        private void AssignWorkFinal_Load(object sender, EventArgs e)
        {
            try
            {
                //cargar el combo con todos los operarios
                comboOperators.DataSource = _service.GetAllOperators().ToList();
                comboOperators.DisplayMember = "FullName";
                comboOperators.ValueMember = "Id";
                comboOperators.SelectedIndex = -1;

                //estilos de botones
                ConfigurarEstilosBotones();

                //cargar la table
                ActualizarTabla();
            }
            catch (ServiceException ex)
            {
                MessageBox.Show(ex.Message);
                this.Close();
            }
        }

        //refrescar el grid
        private void ActualizarTabla()
        {
            // buscamos la incidencia en la que estamos
            var incidencia = _service.GetAssignableIncidents()
                                     .FirstOrDefault(i => i.Id == _incidentId);

            if (incidencia == null) return;

            // si por lo que sea no tiene WorkOrder la creamos
            if (incidencia.WorkOrder == null)
            {
                try
                {
                    _service.CreateWorkOrderIfNotExists(_incidentId);
                    
                    incidencia = _service.GetAssignableIncidents().FirstOrDefault(i => i.Id == _incidentId);
                }
                catch { }
            }

            listaAsignedOperator.DataSource = null;
            listaAsignedOperator.AutoGenerateColumns = true;

            if (incidencia != null && incidencia.WorkOrder != null)
            {
                listaAsignedOperator.DataSource = incidencia.WorkOrder.Operators.ToList();

                // ajustamos las columnas que queremos ver
                ConfigurarGridOperarios();
            }

            listaAsignedOperator.Refresh();
        }

        //esto es para que aparezcan unas columnas en concreto
        private void ConfigurarGridOperarios()
        {
            listaAsignedOperator.AllowUserToAddRows = false;
            listaAsignedOperator.ReadOnly = true;
            listaAsignedOperator.RowHeadersVisible = false;
            listaAsignedOperator.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            listaAsignedOperator.MultiSelect = false;

            // ocultar columnas que no interesan
            string[] ocultas = { "Id", "Password", "Login", "WorkOrders", "ReportedIncidents", "Salary", "AreaId" };
            foreach (string col in ocultas)
            {
                if (listaAsignedOperator.Columns.Contains(col))
                    listaAsignedOperator.Columns[col].Visible = false;
            }

            // configurar nombre
            if (listaAsignedOperator.Columns.Contains("FullName"))
            {
                listaAsignedOperator.Columns["FullName"].Visible = true;
                listaAsignedOperator.Columns["FullName"].HeaderText = "Nombre Operario";
                listaAsignedOperator.Columns["FullName"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }
        }

        private void btnAddOperator_Click(object sender, EventArgs e)
        {
            if (comboOperators.SelectedItem == null)
            {
                MessageBox.Show("Seleccione un operario.");
                return;
            }

            try
            {
                string operatorId = comboOperators.SelectedValue.ToString();

                // llamamos al servicio pasando true para añadir
                _service.AssignOperator(_incidentId, operatorId, true);

                ActualizarTabla();
                MessageBox.Show("Se ha asignado correctamente el operario.");
                ConfigurarEstilosBotones();


            }
            catch (ServiceException ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRemoveOperator_Click(object sender, EventArgs e)
        {
            if (listaAsignedOperator.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un operario de la tabla.");
                return;
            }

            try
            {
                Operator selectedOp = (Operator)listaAsignedOperator.CurrentRow.DataBoundItem;

                // pasamos false para desasignar
                _service.AssignOperator(_incidentId, selectedOp.Id, false);

                ActualizarTabla();
                MessageBox.Show("Se ha eliminado correctamente el operario de la orden.");
                ConfigurarEstilosBotones();


            }
            catch (ServiceException ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }








        //  estilos de botones 
        private void ConfigurarEstilosBotones()
        {
            
            btnRemoveOperator.FlatStyle = FlatStyle.Flat;
            btnRemoveOperator.FlatAppearance.BorderSize = 0;
            btnRemoveOperator.BackColor = Color.Red;
            btnRemoveOperator.ForeColor = Color.White;
           
            btnRemoveOperator.FlatAppearance.MouseOverBackColor = Color.DarkRed;
            btnRemoveOperator.FlatAppearance.MouseDownBackColor = Color.Maroon;

            
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.BackColor = Color.Gray;
            btnClose.ForeColor = Color.White;
            
            btnClose.FlatAppearance.MouseOverBackColor = Color.DimGray;
            btnClose.FlatAppearance.MouseDownBackColor = Color.Black;
        }
    }
}