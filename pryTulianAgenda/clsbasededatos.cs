using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace pryTulianAgenda
{
    internal class clsbasededatos
    {

        string cadenaConexion = "Provider=Microsoft.ACE.OLEDB.12.0; Data Source= ..\\..\\Database11.accdb";
        OleDbConnection coneccionBaseDatos;
        OleDbCommand comandoBaseDatos;
        OleDbDataReader lectorDataReader;
        public string nombreBaseDeDatos;
        public void ConectarBD()
        {
            try
            {

                coneccionBaseDatos = new OleDbConnection(cadenaConexion);
                nombreBaseDeDatos = coneccionBaseDatos.Database;
                coneccionBaseDatos.Open();

                //MessageBox.Show("Conectado a " + nombreBaseDeDatos);
            }
            catch (Exception error)
            {
                MessageBox.Show("No se pudo conectar a la base de datos " + error.Message);
            }

        }
        public void ListarDatos(DataGridView dgvactividades)
        {
            try
            {
                
                coneccionBaseDatos = new OleDbConnection(cadenaConexion);

                
                coneccionBaseDatos.Open();
                comandoBaseDatos = new OleDbCommand();
                comandoBaseDatos.Connection = coneccionBaseDatos;

                
                comandoBaseDatos.CommandText = "SELECT * FROM Actividades";
                lectorDataReader = comandoBaseDatos.ExecuteReader();

                while (lectorDataReader.Read())
                {
                    dgvactividades.Rows.Add(lectorDataReader[0], lectorDataReader[1], lectorDataReader[2], lectorDataReader[3]);
                }
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message);
            }
        }
        public void Agregaractividades(String asd, DateTime Fecha, String Observaciones)
        {
            try
            {
                comandoBaseDatos = new OleDbCommand();
                comandoBaseDatos.Connection = coneccionBaseDatos;
                comandoBaseDatos.CommandType = System.Data.CommandType.Text;
                comandoBaseDatos.CommandText =
                "INSERT INTO Actividades (Asunto, Fecha, Observaciones) " +
                "VALUES (?, ?, ?)";
                                
                comandoBaseDatos.Parameters.AddWithValue("?", asd);
                comandoBaseDatos.Parameters.AddWithValue("?", Fecha);
                comandoBaseDatos.Parameters.AddWithValue("?", Observaciones);
                comandoBaseDatos.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al agregar una actividad: " + ex.Message);
            }

        }
        public void Eliminaractividades(Int32 IdActividad)
        {
            try
            {
                comandoBaseDatos = new OleDbCommand();
                comandoBaseDatos.Connection = coneccionBaseDatos;
                comandoBaseDatos.CommandType = System.Data.CommandType.Text;
                comandoBaseDatos.CommandText =
                    "DELETE FROM Actividades WHERE IdActividad = ?";

                comandoBaseDatos.Parameters.AddWithValue("?", IdActividad);

                comandoBaseDatos.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar actividad: " + ex.Message);

            }
        }
    }
}
