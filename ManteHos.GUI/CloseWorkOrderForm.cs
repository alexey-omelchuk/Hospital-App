using ManteHos.Entities;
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

namespace ManteHos.GUI
{
    public partial class CloseWorkOrderForm : ManteHosFormBase
    {
        private int _filtroId;
        public CloseWorkOrderForm()
        {
            InitializeComponent();
        }

        // constructor que recibe el servicio y aplica estilos
        public CloseWorkOrderForm(IManteHosService service, int idIncidencia) : base(service)
        {
            InitializeComponent();
            Estilos2.Aplicar(this);
            _filtroId = idIncidencia;
        }

        private void CargarDatos()
        {
            //filtramos a partir del id de la incidencia
            var pendingOrders = _service.GetPendingWorkOrders()
                                    .Where(wo => wo.Id == _filtroId)
                                    .ToList();

            BindingSource bSource = new BindingSource();
            bSource.DataSource = pendingOrders;
            gridOrders.DataSource = bSource;

            // configuramos como se ve la tabla de arriba
            ConfigurarGridOrdenes();

            // si hay datos, forzamos la seleccion para que se cargue el detalle
            if (gridOrders.Rows.Count > 0)
            {
                // buscamos la primera celda visible para dar el foco sin error
                DataGridViewCell primeraCeldaVisible = null;

                foreach (DataGridViewCell cell in gridOrders.Rows[0].Cells)
                {
                    if (cell.Visible)
                    {
                        primeraCeldaVisible = cell;
                        break;
                    }
                }

                if (primeraCeldaVisible != null)
                {
                    gridOrders.CurrentCell = primeraCeldaVisible; 
                }

                // marcamos visualmente
                gridOrders.Rows[0].Selected = true;

                // ahora que hay seleccion, cargamos los detalles
                CargarDetallesOrden();
            }
            else
            {
                gridUsedParts.DataSource = null;
                lblTotalCost.Text = "0.00€";
            }
        }

        private void ConfigurarGridOrdenes()
        {
            // configuracion basica visual de la tabla
            gridOrders.ScrollBars = ScrollBars.Both;
            gridOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridOrders.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
            gridOrders.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            // ocultamos columnas que no interesan al usuario
            string[] columnasOcultas = { "Incident", "EndDate", "RepairReport", "UsedParts", "Operators", "IncidentId" };
            foreach (string col in columnasOcultas)
            {
                if (gridOrders.Columns.Contains(col)) gridOrders.Columns[col].Visible = false;
            }

            // renombramos la cabecera
            if (gridOrders.Columns.Contains("StartDate"))
            {
                gridOrders.Columns["StartDate"].HeaderText = "Fecha de Orden";
            }

            // añadimos una columna para el departamento
            if (!gridOrders.Columns.Contains("DepartamentoCol"))
            {
                DataGridViewTextBoxColumn deptCol = new DataGridViewTextBoxColumn();
                deptCol.Name = "DepartamentoCol";
                deptCol.HeaderText = "Departamento / Área";
                //deptCol.Width = 150;
                gridOrders.Columns.Add(deptCol);
            }

            //estilos y eventos de formateo
            gridOrders.CellFormatting -= GridOrders_CellFormatting;
            gridOrders.CellFormatting += GridOrders_CellFormatting;
            gridOrders.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells; // esto para que crezca hacia abajo
            ForzarCentrado(gridOrders);
        }

        

        private void gridOrders_SelectionChanged(object sender, EventArgs e)
        {
            CargarDetallesOrden();
        }

        // si no hay nada seleccionado, limpiamos todo
        private void CargarDetallesOrden()
        {
            // si no hay selección, limpiar y salir
            if (gridOrders.CurrentRow == null)
            {
                gridUsedParts.DataSource = null;
                lblTotalCost.Text = "0.00€";
                txtDescripcion.Clear();
                return;
            }

            // obtenemos la orden seleccionada
            WorkOrder selectedWO = (WorkOrder)gridOrders.CurrentRow.DataBoundItem;

            // mostramos la descripcion en el cuadro de texto inferior
            if (selectedWO.Incident != null)
            {
                txtDescripcion.Text = selectedWO.Incident.Description;
            }
            else
            {
                txtDescripcion.Text = "Sin descripción asociada.";
            }

            // llenamos la tabla de piezas (gridUsedParts)
            if (selectedWO.UsedParts != null && selectedWO.UsedParts.Count > 0)
            {
                gridUsedParts.DataSource = selectedWO.UsedParts.ToList();
                ConfigurarGridPiezas(); 
            }
            else
            {
                gridUsedParts.DataSource = null; // si no tiene piezas, vaciar
            }

            // calculamos el coste total sumando precio por cantidad
            double cost = 0;
            if (selectedWO.UsedParts != null)
            {
                foreach (var up in selectedWO.UsedParts)
                {
                    if (up.Part != null)
                        cost += up.Quantity * up.Part.UnitPrice;
                }
            }
            lblTotalCost.Text = cost.ToString("C2");
        }


        // configuracion de la tabla de piezas
        private void ConfigurarGridPiezas()
        {
            //ocultamos lo que no queremos ver
            string[] aOcultar = { "WorkOrderId", "PartId", "WorkOrder" };

            foreach (string col in aOcultar)
            {
                if (gridUsedParts.Columns.Contains(col))
                    gridUsedParts.Columns[col].Visible = false;
            }

            // configuracion visual de id
            if (gridUsedParts.Columns.Contains("Id"))
            {
                gridUsedParts.Columns["Id"].Width = 50;
                gridUsedParts.Columns["Id"].HeaderText = "ID";
                gridUsedParts.Columns["Id"].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                gridUsedParts.Columns["Id"].ReadOnly = true;
            }

            // configuracion visual de cantidad

            if (gridUsedParts.Columns.Contains("Quantity"))
            {
                gridUsedParts.Columns["Quantity"].HeaderText = "Cantidad";
                gridUsedParts.Columns["Quantity"].Width = 120;
                gridUsedParts.Columns["Quantity"].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                gridUsedParts.Columns["Quantity"].ReadOnly = true;
            }

            
            if (gridUsedParts.Columns.Contains("Part"))
            {
                gridUsedParts.Columns["Part"].HeaderText = "Pieza / Material";
                gridUsedParts.Columns["Part"].Visible = true;
                gridUsedParts.Columns["Part"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                gridUsedParts.Columns["Part"].ReadOnly = true;
            }

            // columna para el checkbox para marcar si esta pendiente
            if (gridUsedParts.Columns.Contains("Needed"))
            {
                var col = gridUsedParts.Columns["Needed"];
                col.HeaderText = "¿Pendiente?";
                col.Width = 120;
                col.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;

                col.ReadOnly = false; // esto es para que sea editable
                col.Visible = true;   // forzamos que sea visible
            }

            // ajustes generales para que el funcione bien
            gridUsedParts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridUsedParts.RowHeadersVisible = false;
            gridUsedParts.ReadOnly = false;

            gridUsedParts.EditMode = DataGridViewEditMode.EditOnEnter;

            ForzarCentrado(gridUsedParts);
        }

        // metodo para centrar 
        private void ForzarCentrado(DataGridView grid)
        {
            foreach (DataGridViewColumn col in grid.Columns)
            {
                col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
        }


        private void btnCloserOrder_Click(object sender, EventArgs e)
        {
            // validamos la selección
            if (gridOrders.CurrentRow == null)
            {
                MessageBox.Show("Seleccione una orden de trabajo.");
                return;
            }

            WorkOrder selectedWO = (WorkOrder)gridOrders.CurrentRow.DataBoundItem;

            // comprobamos si hay piezas pendientes antes de dejar cerrar
            bool hayPendientes = false;
            if (selectedWO.UsedParts != null)
            {
                // Si Needed es true, es que está pendiente
                hayPendientes = selectedWO.UsedParts.Any(up => up.Needed == true);
            }

            if (hayPendientes)
            {
                MessageBox.Show(
                    "No se puede cerrar la orden porque hay piezas pendientes.\n\n" +
                    "Volviendo a la selección de órdenes",
                    "Bloqueo de Cierre",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                this.Close();

                return;
            }

            // si todo esta bien, abrimos el formulario final de cierre
            CloseWorkFinal formFinal = new CloseWorkFinal(_service, selectedWO.Id);

            this.Hide();
            formFinal.ShowDialog();

            this.Close();
        }


        // evento para que el checkbox funcione al instante
        private void GridUsedParts_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gridUsedParts.IsCurrentCellDirty)
            {
                // esto fuerza a guardar el cambio del checkbox inmediatamente
                gridUsedParts.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void gridUsedParts_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            // mostrar el nombre de la pieza en lugar del objeto
            if (gridUsedParts.Columns[e.ColumnIndex].Name == "Part" && e.Value != null)
            {
                // convertimos el valor a un Part
                Part pieza = e.Value as Part;
                if (pieza != null)
                {
                    // mostramos el nombre 
                    e.Value = pieza.Description;
                    e.FormattingApplied = true;
                }
            }
        }

        private void GridOrders_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            // formateo especial para mostrar descripcion e informacion del area en columnas separadas
            if (gridOrders.Columns[e.ColumnIndex].Name == "Incident" && e.Value != null)
            {
                var incidente = e.Value as Incident;
                if (incidente != null)
                {
                    e.Value = $"{incidente.Description} ({incidente.Area.Name})";
                    e.FormattingApplied = true;
                }
            }

            if (gridOrders.Columns[e.ColumnIndex].Name == "DepartamentoCol")
            {
                var row = gridOrders.Rows[e.RowIndex];
                var workOrder = row.DataBoundItem as WorkOrder;

                if (workOrder != null && workOrder.Incident != null && workOrder.Incident.Area != null)
                {
                    e.Value = workOrder.Incident.Area.Name.ToString();
                    e.FormattingApplied = true;
                }
                else
                {
                    e.Value = "Sin asignar";
                    e.FormattingApplied = true;
                }
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void CloseWorkOrderForm_Load(object sender, EventArgs e)
        {
            try
            {
                // conectamos los eventos importantes de las tablas
                gridUsedParts.CurrentCellDirtyStateChanged += GridUsedParts_CurrentCellDirtyStateChanged;
                gridUsedParts.CellFormatting += gridUsedParts_CellFormatting;

                CargarDatos();


                //estilos de botones
                btnCloserOrder.FlatStyle = FlatStyle.Flat;
                btnCloserOrder.FlatAppearance.BorderSize = 0;
                btnCloserOrder.BackColor = Color.Red;
                btnCloserOrder.ForeColor = Color.White;

                btnCloserOrder.MouseEnter += (s, ev) => btnCloserOrder.BackColor = Color.DarkRed;
                btnCloserOrder.MouseLeave += (s, ev) => btnCloserOrder.BackColor = Color.Red;

                btnCancel.FlatStyle = FlatStyle.Flat;
                btnCancel.FlatAppearance.BorderSize = 0;
                btnCancel.BackColor = Color.Gray;
                btnCancel.ForeColor = Color.White;

                btnCancel.MouseEnter += (s, ev) => btnCancel.BackColor = Color.DimGray;
                btnCancel.MouseLeave += (s, ev) => btnCancel.BackColor = Color.Gray;
            }
            catch (ServiceException ex)
            {
                // si falla algo al inicio, mostramos aviso y cerramos
                MessageBox.Show(ex.Message, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close();
            }
        }


        //para evitar errores

        private void label1_Click(object sender, EventArgs e) { }
        private void txtReportRepair_TextChanged(object sender, EventArgs e) { }
        private void gridUsedParts_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
    }
}