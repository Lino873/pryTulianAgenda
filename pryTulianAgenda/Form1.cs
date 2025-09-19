using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pryTulianAgenda
{
    public partial class frmagenda : Form
    {
        public frmagenda()
        {
            InitializeComponent();
        }

        private void frmagenda_Load(object sender, EventArgs e)
        {
            clsbasededatos conexion = new clsbasededatos();
            conexion.ConectarBD();
        }

        private void btnagregar_Click(object sender, EventArgs e)
        { 
            frmactividades frmactividades = new frmactividades();
            frmactividades.Show();
        }
    }
}
