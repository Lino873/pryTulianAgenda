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
    public partial class frmactividades : Form
    {
        public frmactividades()
        {
            InitializeComponent();
        }

        private void btnaceptar_Click(object sender, EventArgs e)
        {
            clsbasededatos conexion = new clsbasededatos();
            conexion.ConectarBD();
            conexion.Agregaractividades(txtactividad.Text, Convert.ToDateTime(dtpfecha.Value), txtobservacion.Text);


        }

        private void btncancelar_Click(object sender, EventArgs e)
        {
            frmagenda frmagenda = new frmagenda();
            frmagenda.Show();
        }

        private void frmactividades_Load(object sender, EventArgs e)
        {

        }
    }
}