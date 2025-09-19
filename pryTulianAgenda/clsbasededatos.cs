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

                MessageBox.Show("Conectado a " + nombreBaseDeDatos);
            }
            catch (Exception error)
            {
                MessageBox.Show("No se pudo conectar a la base de datos " + error.Message);
            }

        }
        public void Agregaractividades(String Asunto, DateTime Fecha, String Observaciones)
        {
            try
            {
                comandoBaseDatos = new OleDbCommand();
                comandoBaseDatos.Connection = coneccionBaseDatos;
                comandoBaseDatos.CommandType = System.Data.CommandType.Text;
                comandoBaseDatos.CommandText =
                "INSERT INTO Actividades (Asunto, Fecha, Observaciones) " +
                "VALUES (?, ?, ?)";
                                
                comandoBaseDatos.Parameters.AddWithValue("?", Asunto);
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
