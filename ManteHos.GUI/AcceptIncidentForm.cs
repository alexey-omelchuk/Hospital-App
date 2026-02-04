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
    public partial class AcceptIncidentForm : ManteHosFormBase
    {
        public AcceptIncidentForm()
        {
            InitializeComponent();
        }

        private int _id;

        public AcceptIncidentForm(IManteHosService s, int id) : base(s)
        {
            InitializeComponent();
            _id = id;
            Estilos2.Aplicar(this);

        }

        private void AcceptIncidentForm_Load(object sender, EventArgs e)
        {
            //cargar prioridades en el combo
            comboPriority.DataSource = Enum.GetValues(typeof(Priority));
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            //recoger datos
            string areaName = txtArea.Text.Trim();
            Priority priority = (Priority)comboPriority.SelectedItem;

            if (string.IsNullOrEmpty(areaName))
            {
                MessageBox.Show("El campo Área no puede estar vacío."); return;
            }

            try
            {
                // intentamos guardar la revisión.
                // si el area no existe en la BD, el servicio tira una excepcion
                _service.ReviewIncident(_id, true, areaName, priority, null);

                
                MessageBox.Show($"Incidencia aceptada y asignada a '{areaName}'.");
                this.Close();
            }
            catch (ServiceException ex)
            {
                

                MessageBox.Show("El Área escrita NO EXISTE en el sistema.\nPor favor, corríjala.",
                                "Error de Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                // seleccionamos el texto para que el usuario pueda corregirlo rapido
                txtArea.SelectAll();
                txtArea.Focus();
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
