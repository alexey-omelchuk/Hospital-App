using ManteHos.Services;
using ManteHos.Entities; 
using System;
using System.Windows.Forms;

namespace ManteHos.GUI
{
    public partial class AddPartForm : ManteHosFormBase
    {
        public AddPartForm()
        {
            InitializeComponent();
        }

        public AddPartForm(IManteHosService service) : base(service)
        {
            InitializeComponent();
            Estilos2.Aplicar(this);

        }

        private void añadirPiezaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AddPartForm form = new AddPartForm(_service);
            form.ShowDialog();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtDescription.Text)) // ver si hay algo o nada
            {
                MessageBox.Show("El nombre y la descripción son obligatorios.", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                //Generamos un id único a partir de la hora
                string newId = "P-" + DateTime.Now.Ticks.ToString().Substring(12);

                
                Part newPart = new Part(
                    newId,
                    (int) numPrice.Value,      
                    txtDescription.Text,    
                    0,
                    txtName.Text,
                    (float) numPrice.Value
                );

                _service.AddPart(newPart);

                MessageBox.Show("Pieza añadida al inventario correctamente.", "Éxito",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (ServiceException ex)
            {
                MessageBox.Show(ex.Message, "Error del Servicio", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocurrió un error inesperado: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}