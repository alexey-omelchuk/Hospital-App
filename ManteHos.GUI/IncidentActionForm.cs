using ManteHos.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ManteHos.GUI
{
    public partial class IncidentActionForm : ManteHosFormBase
    {
        public IncidentActionForm(){
           InitializeComponent();
         }

        private int _id;

        // guardamos el id de la incidencia para saber cual estamos revisando
        public IncidentActionForm(IManteHosService service, int id) : base(service)
        {
            InitializeComponent();
            _id = id;
            Estilos2.Aplicar(this);
        }

        private void IncidentActionForm_Load(object sender, EventArgs e)
        {
            //filtramos a partir del id
            var inc = _service.GetPendingIncidents().FirstOrDefault(i => i.Id == _id);
            if (inc != null)
            {
                // a partir del id metemos los datos
                lblDate.Text = inc.ReportDate.ToShortDateString();
                lblReporter.Text = inc.Reporter.FullName;
                txtDesc.Text = inc.Description;
                txtServicio.Text = inc.Department;
                this.Text = $"Revisión de Incidencia Nº {inc.Id}";
            }
        }

        private void btnAccept_Click(object sender, EventArgs e)
        {
            // si decidimos aceptar, abrimos el formulario de aceptacion
            // ocultamos este primero para que la transicion quede bonita
            AcceptIncidentForm frm = new AcceptIncidentForm(_service, _id);
            this.Hide();
            frm.ShowDialog();
            this.Close();
        }

        private void btnReject_Click(object sender, EventArgs e)
        {
            // lo mismo si decidimos rechazar, nos vamos a la ventana de rechazo
            RejectIncidentForm frm = new RejectIncidentForm(_service, _id);
            this.Hide();
            frm.ShowDialog();
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            // cerramos y volvemos a la lista
            this.Close();
        }
    }
}
