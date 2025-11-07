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
            dgvactividades.Columns[0].Visible = false;
        }

        private void frmagenda_Load(object sender, EventArgs e)
        {
            clsbasededatos conexion = new clsbasededatos();
            conexion.ConectarBD();
            conexion.ListarDatos(dgvactividades);
        }

        private void btnagregar_Click(object sender, EventArgs e)
        { 
            frmactividades frmactividades = new frmactividades();
            frmactividades.ShowDialog();
            clsbasededatos conexion = new clsbasededatos();
            dgvactividades.Rows.Clear();
            conexion.ListarDatos(dgvactividades);
        }

        private void btneliminar_Click(object sender, EventArgs e)
        {

            if (dgvactividades.CurrentRow != null)
            {
                Int32 id = Convert.ToInt32(dgvactividades.CurrentRow.Cells["id"].Value);

                clsbasededatos conexion = new clsbasededatos();
                conexion.ConectarBD();
                conexion.Eliminaractividades(id);
                dgvactividades.Rows.Clear();
                conexion.ListarDatos(dgvactividades);



            }
        }
    }
}
