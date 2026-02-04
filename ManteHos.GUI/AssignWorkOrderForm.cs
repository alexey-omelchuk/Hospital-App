using ManteHos.Entities;
using ManteHos.Services;
using System;
using System.Linq;
using System.Windows.Forms;
using System.Drawing;

namespace ManteHos.GUI
{
    public partial class AssignWorkOrderForm : ManteHosFormBase
    {
        private int _filtroId;

        public AssignWorkOrderForm()
        {
            InitializeComponent();
        }

        public AssignWorkOrderForm(IManteHosService service, int idIncidencia) : base(service)
        {
            InitializeComponent();
            Estilos2.Aplicar(this);
            _filtroId = idIncidencia;
        }

        private void AssignWorkOrderForm_Load(object sender, EventArgs e)
        {
            try
            {
                CargarDatos();
            }
            catch (ServiceException)
            {
                MessageBox.Show("Error al cargar datos.");
                this.Close();
            }
        }

        private void CargarDatos()
        {
            var incidenciaFiltrada = _service.GetAssignableIncidents()
                                             .Where(i => i.Id == _filtroId)
                                             .ToList();

            gridIncidents.DataSource = incidenciaFiltrada;
            ConfigurarGrid();

            if (gridIncidents.Rows.Count > 0)
            {
                gridIncidents.Rows[0].Selected = true;
            }
        }

       
        private void btnViewOperators_Click(object sender, EventArgs e) 
        {
            if (gridIncidents.Rows.Count == 0) return;
            Incident selectedIncident = (Incident)gridIncidents.Rows[0].DataBoundItem;

            // Abrimos el formulario final solo para gestionar
            AssignWorkFinal formFinal = new AssignWorkFinal(_service, selectedIncident.Id);

            this.Hide();
            formFinal.ShowDialog(); // Esperamos a que cierre la gestión de operarios
            this.Show(); // Volvemos a mostrar este formulario

            // Opcional: Recargar datos por si cambió algo relevante visualmente
            CargarDatos(); 
        }

        private void btnFinishAssignment_Click(object sender, EventArgs e)
        {
            if (gridIncidents.Rows.Count == 0) return;
            Incident selectedIncident = (Incident)gridIncidents.Rows[0].DataBoundItem;

            var freshIncident = _service.GetIncidentDetails(selectedIncident.Id);

            if (freshIncident.WorkOrder != null)
            {
                
                if (freshIncident.WorkOrder.Operators == null || freshIncident.WorkOrder.Operators.Count == 0)
                {
                    MessageBox.Show(
                        "No es posible guardar la orden de trabajo.\n\n" +
                        "Motivo: No hay ningún operario asignado.\n" +
                        "Por favor, asigne al menos un operario antes de finalizar.",
                        "Faltan Operarios",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return; 
                }
            }
            else
            {
                //por seguridad
                MessageBox.Show("Error: Esta incidencia no tiene orden de trabajo asociada.");
                return;
            }

            // confirmación
            DialogResult confirm = MessageBox.Show(
                "¿Está seguro de que desea finalizar la asignación de esta orden?\n\n",
                "Confirmar Finalización",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm == DialogResult.No) return;

            try
            {
                // llamamos al servicio para cambiar el estado a PENDING
                _service.FinishAssignment(selectedIncident.Id);

                MessageBox.Show(
                    "Asignación finalizada correctamente.",
                    "Proceso Completado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al finalizar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void gridIncidents_SelectionChanged(object sender, EventArgs e) {
            if (gridIncidents.CurrentRow != null)
            {
                //obtenemos la incidencia
                Incident selectedIncident = (Incident)gridIncidents.CurrentRow.DataBoundItem;

                if (selectedIncident != null)
                {
                    
                    txtDescripcion.Text = selectedIncident.Description;
                    txtDepartamento.Text = selectedIncident.Department;
                }
            }
            else
            {
                txtDescripcion.Clear();
                txtDepartamento.Clear();
            }
        }

        private void ConfigurarGrid()
        {
            gridIncidents.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
            gridIncidents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            string[] columnasOcultas = {
        "Department", "Description", "RejectionReason", "CostOfUsedParts",
        "Area", "AreaId", "EmployeeId", "Duration", "WorkOrder"
    };

            foreach (string col in columnasOcultas)
                if (gridIncidents.Columns.Contains(col)) gridIncidents.Columns[col].Visible = false;

            //configurar columnas
            if (gridIncidents.Columns.Contains("Id"))
            {
                gridIncidents.Columns["Id"].Visible = true;
                gridIncidents.Columns["Id"].HeaderText = "ID";
                gridIncidents.Columns["Id"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            }

            if (gridIncidents.Columns.Contains("ReportDate"))
            {
                gridIncidents.Columns["ReportDate"].HeaderText = "Fecha";
                gridIncidents.Columns["ReportDate"].AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
            }

            if (gridIncidents.Columns.Contains("Priority"))
            {
                gridIncidents.Columns["Priority"].HeaderText = "Prioridad";
                gridIncidents.Columns["Priority"].AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
            }

            if (gridIncidents.Columns.Contains("Status"))
            {
                gridIncidents.Columns["Status"].HeaderText = "Estado";
                gridIncidents.Columns["Status"].AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
            }

            if (gridIncidents.Columns.Contains("Reporter"))
            {
                gridIncidents.Columns["Reporter"].HeaderText = "Reportado por";
                gridIncidents.Columns["Reporter"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }

            gridIncidents.CellFormatting -= GridIncidents_CellFormatting;
            gridIncidents.CellFormatting += GridIncidents_CellFormatting;

            gridIncidents.SelectionChanged -= gridIncidents_SelectionChanged;
            gridIncidents.SelectionChanged += gridIncidents_SelectionChanged;
        }

        private void GridIncidents_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (gridIncidents.Columns[e.ColumnIndex].Name == "Reporter" && e.Value is Employee emp)
            {
                e.Value = emp.FullName; 
                e.FormattingApplied = true;
            }
        }
    }
}