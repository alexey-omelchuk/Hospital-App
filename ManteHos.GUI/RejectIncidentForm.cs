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
    public partial class RejectIncidentForm : ManteHosFormBase
    {
        public RejectIncidentForm()
        {
            InitializeComponent();
        }

        private int _id;
        public RejectIncidentForm(IManteHosService s, int id) : base(s) 
        { 
            InitializeComponent(); 
            _id = id;
            Estilos2.Aplicar(this);

        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtReason.Text))
            {
                MessageBox.Show("Escriba un motivo."); return;
            }
            try
            {
                // rechazamos y pasamos la razón
                _service.ReviewIncident(_id, false, null, default(Priority), txtReason.Text);
                MessageBox.Show("Incidencia RECHAZADA.");
                this.Close();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
