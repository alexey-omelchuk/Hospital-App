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
    public partial class ReviewIncidentForm : ManteHosFormBase
    {
        public ReviewIncidentForm()
        {
            InitializeComponent();
        }

        public ReviewIncidentForm(IManteHosService service) : base(service)
        {
            InitializeComponent();
            Estilos2.Aplicar(this);
        }

        private void ReviewIncidentForm_Load(object sender, EventArgs e)
        {
           

            

            RefreshGrid();


            
           
            // boton cancelar
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.BackColor = Color.Gray;
            btnClose.ForeColor = Color.White;

            // forzar el color Gris
            btnClose.MouseEnter += (s, ev) => {
                btnClose.BackColor = Color.DimGray; 
            };
            btnClose.MouseLeave += (s, ev) => {
                btnClose.BackColor = Color.Gray;    
            };
        }



        private void RefreshGrid()
        {
            try
            {
                var incidenciasVisuales = _service.GetPendingIncidents()
                    .Select(i => new
                    {
                        Id = i.Id,
                        
                    })
                    .ToList();

                // enlazamos los id a la tabla
                BindingSource bSource = new BindingSource();
                bSource.DataSource = incidenciasVisuales;
                gridIncidents.DataSource = bSource;

                // rectificacion visual
                gridIncidents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar: " + ex.Message);
            }
        }


        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        private void btnProcess_Click(object sender, EventArgs e)
        {
            // validamos por seguridad
            if (gridIncidents.CurrentRow == null) return;

            // cogemos id
            int id = (int)gridIncidents.CurrentRow.Cells["Id"].Value;

            // abrimos la nueva ventana
            IncidentActionForm frm = new IncidentActionForm(_service, id);
            this.Hide();      
            frm.ShowDialog(); 
            this.Show();      

            // refresacamos
            RefreshGrid();
        }

        // controlar activacion boton
        private void gridIncidents_SelectionChanged(object sender, EventArgs e)
        {
            // si hay filas seleccionadas activamos. Si no, desactivamos.
            bool haySeleccion = (gridIncidents.SelectedRows.Count > 0);

            btnProcess.Enabled = haySeleccion;
        }
    }
}