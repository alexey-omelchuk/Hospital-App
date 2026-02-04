using ManteHos.Entities;
using ManteHos.Services;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace ManteHos.GUI
{
    public partial class CloseWorkFinal : ManteHosFormBase
    {
        private int _workOrderId;

        public CloseWorkFinal() { InitializeComponent(); }

        // constructor
        // aqui recibimos el servicio y el id de la orden para saber cual cerrar
        public CloseWorkFinal(IManteHosService service, int workOrderId) : base(service)
        {
            InitializeComponent();
            Estilos2.Aplicar(this);
            //esto del id es para que los permisos esten correctamente asignados
            _workOrderId = workOrderId;
            btnCancel.BackColor = Color.Gray;

            // ponemos la fecha actual por defecto porque no salia
            dateTimePicker1.Value = DateTime.Now;

        }

        private void CloseWorkFinal_Load(object sender, EventArgs e)
        {
            dateTimePicker1.Value = DateTime.Now;

            // ponemos el boton de confirmar bien rojo para que se vea que es una accion importante

            btnCloserOrder.BackColor = Color.Red;
            btnCloserOrder.ForeColor = Color.White;
            btnCloserOrder.Text = "CONFIRMAR CIERRE";

            // el de cancelar en gris para que no destaque tanto
            btnCancel.BackColor = Color.Gray;
        }

        private void btnCloserOrder_Click(object sender, EventArgs e)
        {
            // si el usuario no ha escrito nada, le avisamos porque el reporte es obligatorio
            if (string.IsNullOrWhiteSpace(txtReportRepair.Text))
            {
                MessageBox.Show("Por favor, escriba un reporte de la reparación.", "Falta Información", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // comprobamos que no ponga una fecha del futuro (damos 1 minuto de margen por si acaso)
            if (dateTimePicker1.Value > DateTime.Now.AddMinutes(1))
            {
                MessageBox.Show("La fecha de cierre no puede ser futura.");
                return;
            }

            try
            {
                // llamamos al servicio para que cierre la orden en la base de datos
                _service.CloseWorkOrder(_workOrderId, txtReportRepair.Text, dateTimePicker1.Value);

                MessageBox.Show("La Orden de Trabajo ha sido cerrada correctamente.", "Cierre Exitoso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // todo ha ido bien, asi que cerramos la ventana
                this.Close();
            }
            catch (ServiceException ex)
            {
                // si falla algo en el servicio, mostramos el error
                MessageBox.Show(ex.Message, "Error al Cerrar", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}