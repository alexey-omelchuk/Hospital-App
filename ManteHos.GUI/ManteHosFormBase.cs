using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using ManteHos.Services; 

namespace ManteHos.GUI
{
    
    public partial class ManteHosFormBase : Form
    {
        
        protected IManteHosService _service;

        // constructor vacio
        public ManteHosFormBase()
        {
            InitializeComponent();
            Estilos.AplicarTema(this);

        }

        // constructor bueno
        public ManteHosFormBase(IManteHosService service) : this()
        {
            this._service = service;
            Estilos.AplicarTema(this);

        }
    }
}
