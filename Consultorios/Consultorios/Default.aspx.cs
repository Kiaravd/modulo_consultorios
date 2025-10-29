using System;
using System.Collections.Generic;
using System.Data;
using System.EnterpriseServices.CompensatingResourceManager;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Consultorios
{
    public partial class Default : System.Web.UI.Page
    {
        private int ConsultorioEditando
        {
            get { return ViewState["ConsultorioEditando"] != null ? (int)ViewState["ConsultorioEditando"] : 0; }
            set { ViewState["ConsultorioEditando"] = value; }
        }

        private bool ModoEdicion
        {
            get { return ViewState["ModoEdicion"] != null ? (bool)ViewState["ModoEdicion"] : false; }
            set { ViewState["ModoEdicion"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarAreasBD();
            }

            System.Diagnostics.Debug.WriteLine($"Page_Load - ModoEdicion: {ModoEdicion}, ConsultorioEditando: {ConsultorioEditando}");
        }

        private void CargarAreasBD()
        {
            try
            {
                conexiones db = new conexiones();
                db.CargarAreas(dropAreas);
            }
            catch (Exception ex)
            {
                estadoRegistro.Text = "Error cargando áreas:" + ex.Message;
            }
        }

        private void SalirModoEdicion()
        {
            ConsultorioEditando = 0;
            ModoEdicion = false;
            btnGuardar.Text = "Registrar Consultorio";
        }

        private void LimpiarFormulario()
        {
            nombreC.Text = string.Empty;
            dropAreas.SelectedValue = "0";
            check.Checked = true;
            estadoRegistro.Text = string.Empty;
            SalirModoEdicion();
        }

        protected void BtnCancelar(object sender, EventArgs e)
        {
            LimpiarFormulario();
            estadoRegistro.Text = "Operación cancelada";
        }

        protected void BtnNuevoRegistro(object sender, EventArgs e)
        {
            formC.Visible = true;
            ListaCon.Visible = false;
            LimpiarFormulario();
            estadoRegistro.Text = "Creando nuevo consultorio...";
        }

        private void CargarConsultoriosActivos()
        {
            try
            {
                conexiones db = new conexiones();
                DataTable dt = db.ListarConsultorios(); 

                DataTable dtActivos = dt.Clone(); 
                DataRow[] filasActivas = dt.Select("Estado = true");

                foreach (DataRow row in filasActivas)
                {
                    dtActivos.ImportRow(row);
                }

                gridConsultorios.DataSource = dtActivos;
                gridConsultorios.DataBind();
            }
            catch (Exception ex)
            {
                estadoRegistro.Text = "Error cargando consultorios activos: " + ex.Message;
            }
        }

        private void CargarConsultorios()
        {
            try
            {
                conexiones db = new conexiones();
                DataTable dt = db.ListarConsultorios();

                gridConsultorios.DataSource = dt;
                gridConsultorios.DataBind();
            }
            catch (Exception ex)
            {
                estadoRegistro.Text = "Error cargando consultorios: " + ex.Message;
            }
        }

        protected void GridConsultorios_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Editar")
            {
                int consultorioID = Convert.ToInt32(e.CommandArgument);
                EditarConsultorio(consultorioID);
            }
            else if (e.CommandName == "Eliminar")
            {
                int consultorioID = Convert.ToInt32(e.CommandArgument);
                EliminarConsultorio(consultorioID);
            }
        }

        private void EditarConsultorio(int id)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("INICIANDO EDICIon");
                System.Diagnostics.Debug.WriteLine($"ID a editar: {id}");

                conexiones db = new conexiones();
                DataTable dt = db.ObtenerConsultorioPorID(id);

                System.Diagnostics.Debug.WriteLine($"Filas obtenidas: {dt.Rows.Count}");

                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];

                    System.Diagnostics.Debug.WriteLine($"Datos obtenidos - Nombre: {row["Nombre"]}, AreaID: {row["AreaMedicaID"]}, Estado: {row["Estado"]}");

                    nombreC.Text = row["Nombre"].ToString();
                    dropAreas.SelectedValue = row["AreaMedicaID"].ToString();
                    check.Checked = Convert.ToBoolean(row["Estado"]);

                    ConsultorioEditando = id;
                    ModoEdicion = true;

                    btnGuardar.Text = "Actualizar Consultorio";

                    formC.Visible = true;
                    ListaCon.Visible = false;

                    estadoRegistro.Text = $"Editando consultorio: {row["Nombre"]}";

                    System.Diagnostics.Debug.WriteLine($" EDICIÓN CONFIGURADA - ModoEdicion: {ModoEdicion}, ConsultorioEditando: {ConsultorioEditando}");
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine("ERROR: No se encontró el consultori ");
                    estadoRegistro.Text = "No se encontró el consultorio para editar";
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ERROR EN EditarConsultorio: {ex.Message}");
                estadoRegistro.Text = "Error al cargar consultorio: " + ex.Message;
            }
        }

        private void EliminarConsultorio(int id)
        {
            try
            {
                conexiones db = new conexiones();
                bool resultado = db.EliminarConsultorio(id);

                if (resultado)
                {
                    estadoRegistro.Text = "Consultorio eliminado correctamente";
                    CargarConsultorios();
                }
                else
                {
                    estadoRegistro.Text = "Error al eliminar el consultorio";
                }
            }
            catch (Exception ex)
            {
                estadoRegistro.Text = "Error: " + ex.Message;
            }
        }

        protected void BtnListarC(object sender, EventArgs e)
        {
            formC.Visible = false;
            ListaCon.Visible = true;
            LimpiarFormulario();
            CargarConsultorios();
        }

        protected void BtnConActivos(object sender, EventArgs e)
        {
            formC.Visible = false;
            ListaCon.Visible = true;
            LimpiarFormulario();
            CargarConsultoriosActivos();

        }



        protected void BtnGuardar_C(object sender, EventArgs e)
        {
            string nombreConsultorio = nombreC.Text;
            int areaID = int.Parse(dropAreas.SelectedValue);
            int CheckVal = check.Checked ? 1 : 0;

            System.Diagnostics.Debug.WriteLine($"BOTON GUARDAR PRESIONADO");
            System.Diagnostics.Debug.WriteLine($"ModoEdicion: {ModoEdicion}, ConsultorioEditando: {ConsultorioEditando}");

            if (string.IsNullOrEmpty(nombreC.Text.Trim()))
            {
                estadoRegistro.Text = "El nombre del consultorio es requerido";
                return;
            }

            if (dropAreas.SelectedValue == "0")
            {
                estadoRegistro.Text = "Debe seleccionar un área médica";
                return;
            }

            try
            {
                conexiones db = new conexiones();
                int resultado;

                if (ModoEdicion && ConsultorioEditando > 0)
                {
                    System.Diagnostics.Debug.WriteLine(" MODO ACTUALIZACIÓN");
                    resultado = db.ActualizarConsultorio(ConsultorioEditando, nombreConsultorio, areaID, CheckVal);
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine("MODO INSERCIÓN");
                    resultado = db.InsertarConsultorios(nombreConsultorio, areaID, CheckVal);
                }

                System.Diagnostics.Debug.WriteLine($"RESULTADO FINAL: {resultado}");

                switch (resultado)
                {
                    case int k when k > 0:
                        estadoRegistro.Text = ModoEdicion ?
                            "Consultorio actualizado correctamente" :
                            $"Consultorio creado (ID: {resultado})";
                        break;
                    case -1:
                        estadoRegistro.Text = "El nombre no puede estar vacío";
                        break;
                    case -2:
                        estadoRegistro.Text = "El nombre es mayor a 50 caracteres";
                        break;
                    case -3:
                        estadoRegistro.Text = "El área médica no existe";
                        break;
                    case -5:
                        estadoRegistro.Text = "Ya existe un consultorio con ese nombre en esa area";
                        break;
                    case -10:
                        estadoRegistro.Text = "Error general en la base de datos";
                        break;
                    case -77:
                        estadoRegistro.Text = "Error en el stored procedure (código -77)";
                        break;
                    default:
                        estadoRegistro.Text = $"Error desconocido (Código: {resultado})";
                        break;
                }

                if (resultado > 0)
                {
                    LimpiarFormulario();
                    SalirModoEdicion();
                }
            }
            catch (Exception ex)
            {
                estadoRegistro.Text = "No se pudo guardar el consultorio: " + ex.Message;
            }
        }
    }
}