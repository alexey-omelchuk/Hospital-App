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
    public partial class AddIncidentForm : ManteHosFormBase
    {
        public AddIncidentForm()
        {
            InitializeComponent();
        }

        public AddIncidentForm(IManteHosService service) : base(service)
        {
            InitializeComponent();
            //estilos
            Estilos2.Aplicar(this);

            dateTimePicker1.Value = DateTime.Now;

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                DateTime fechaParaEnviar;

                // comprobamos si el usuario ha marcado una fecha especifica
                if (dateTimePicker1.Checked)
                {
                    fechaParaEnviar = dateTimePicker1.Value.Date;
                }
                else
                {
                    
                    fechaParaEnviar = DateTime.Now.Date;
                }

                try
                {
                    // mandamos a guardar la incidencia
                    _service.AddIncident(txtDepartment.Text, txtDescription.Text, fechaParaEnviar);

                    MessageBox.Show("Incidencia registrada con éxito.", "Información",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // establecemos el resultado OK para que el padre sepa que se guardo
                    this.DialogResult = DialogResult.OK;

                    this.Close();
                }

                catch (ServiceException ex)
                {
                    MessageBox.Show("Error inesperado: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (ServiceException ex)
            {
                MessageBox.Show("Error inesperado: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;

            
            this.Close();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
