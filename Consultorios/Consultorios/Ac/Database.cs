using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web.UI.WebControls;
using System.Linq;
using System.Web;

public class conexiones
{
    private string connectionString;

    public conexiones()
    {
        connectionString = ConfigurationManager.ConnectionStrings["consultorioBD"].ConnectionString;
    }

    public void CargarAreas(DropDownList areas)
    {
        areas.Items.Clear();
        areas.Items.Add(new ListItem("Seleccione un area", "0"));

        try
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("ListarAreasMedicas", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    string id = reader["id"].ToString();
                    string nombre = reader["nombre"].ToString();
                    areas.Items.Add(new ListItem(nombre, id));
                }
            }
        }
        catch (SqlException sq)
        {
            System.Diagnostics.Debug.WriteLine("Error de SQL Server: " + sq.Message);
        }
        catch (Exception e)
        {
            System.Diagnostics.Debug.WriteLine("Error general al cargar áreas: " + e.Message);
        }
    }

    public int InsertarConsultorios(string nombre, int area, int checkV)
    {
        try
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("InsercionConsultorio", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@NombreConsultorio", nombre);
                cmd.Parameters.AddWithValue("@areaID", area);
                cmd.Parameters.AddWithValue("@Estado", checkV);

                SqlParameter returnValue = new SqlParameter();
                returnValue.Direction = ParameterDirection.ReturnValue;
                cmd.Parameters.Add(returnValue);

                conn.Open();
                cmd.ExecuteNonQuery();

                return Convert.ToInt32(returnValue.Value);
            }
        }
        catch (Exception ex)
        {
            throw new Exception("Error al insertar consultorio: " + ex.Message);
        }
    }

    public DataTable ListarConsultorios()
    {
        try
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("ListarConsultorios", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                conn.Open();

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            return dt;
        }
        catch (SqlException sq)
        {
            System.Diagnostics.Debug.WriteLine("Error de SQL Server: " + sq.Message);
            return null;
        }
        catch (Exception e)
        {
            System.Diagnostics.Debug.WriteLine("Error al cargar consultorios: " + e.Message);
            return null;
        }
    }

    public bool EliminarConsultorio(int consultorioID)
    {
        try
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("EliminarConsultorio", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ConsultorioID", consultorioID);

                conn.Open();
                int result = cmd.ExecuteNonQuery();
                return result > 0;
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine("Error al eliminar consultorio: " + ex.Message);
            return false;
        }
    }

    public DataTable ObtenerConsultorioPorID(int id)
    {
        DataTable dt = new DataTable();
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            SqlCommand cmd = new SqlCommand("ObtenerConsultorioPorID", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ConsultorioID", id);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
        }
        return dt;
    }

    public int ActualizarConsultorio(int id, string nombre, int areaID, int estado)
    {
        try
        {
            System.Diagnostics.Debug.WriteLine("Inicia la actualizacion--------------------");
            System.Diagnostics.Debug.WriteLine($"ID: {id}, Nombre: {nombre}, AreaID: {areaID}, Estado: {estado}");

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("ActualizarConsultorio", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@ConsultorioID", id);
                cmd.Parameters.AddWithValue("@NombreConsultorio", nombre);
                cmd.Parameters.AddWithValue("@AreaID", areaID);
                cmd.Parameters.AddWithValue("@Estado", estado);

                SqlParameter returnValue = new SqlParameter();
                returnValue.Direction = ParameterDirection.ReturnValue;
                cmd.Parameters.Add(returnValue);

                conn.Open();
                System.Diagnostics.Debug.WriteLine("Conexión abierta, ejecutando comando...");

                cmd.ExecuteNonQuery();

                int resultado = Convert.ToInt32(returnValue.Value);
                System.Diagnostics.Debug.WriteLine($"RESULTADO SP: {resultado}");

                return resultado;
            }
        }
        catch (SqlException sqlex)
        {
            System.Diagnostics.Debug.WriteLine($" ERROR SQL: {sqlex.Message}");
            System.Diagnostics.Debug.WriteLine($"numero: {sqlex.Number}, Procedimiento: {sqlex.Procedure}");
            throw new Exception("Error SQL al actualizar consultorio: " + sqlex.Message);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($" ERROR GENERAL: {ex.Message}");
            throw new Exception("Error al actualizar consultorio: " + ex.Message);
        }
    }
}