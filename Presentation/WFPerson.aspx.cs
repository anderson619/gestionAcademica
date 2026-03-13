using System;
using Logic;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;

namespace Presentation
{
    public partial class WTPerson : System.Web.UI.Page
    {

        private int per_id;
        private string per_nombres;
        private string per_apellidos;
        private string per_direccion;
        private string per_telefono;
        private bool executed = false;

        PersonLogic objPer = new PersonLogic();

        protected void Page_Load(object sender, EventArgs e)
        {

            if (!Page.IsPostBack)
            {
                TBId.Visible = false;
                showPerson();
            }


        }

        private void limpiarCajas()
        {
            TBId.Text = "";
            TBNombre.Text = "";
            TBApellido.Text = "";
            TBDireccion.Text = "";
            TBTelefono.Text = "";
        }

        public void showPerson()
        {
            DataSet objData = new DataSet();
            objData = objPer.showPerson();
            GVPerson.DataSource = objData;
            GVPerson.DataBind();
           
        }

        protected void BtnSave_Click(object sender, EventArgs e)
        {
            per_nombres = TBNombre.Text;
            per_apellidos = TBApellido.Text;
            per_direccion = TBDireccion.Text;
            per_telefono = TBTelefono.Text;

            executed = objPer.savePerson(per_nombres , per_apellidos , per_direccion , per_telefono );
            if (executed)
            {
                LblMsj.Text = "Se guardo exitosamente ";
                limpiarCajas();
                showPerson();
               
            }
            else
            {
                LblMsj.Text = "error al guardar";
            }
        }

        protected void BtnUpdate_Click(object sender, EventArgs e)
        {
            per_id = Convert.ToInt32(TBId.Text);
            per_nombres = TBNombre.Text;
            per_apellidos = TBApellido.Text;
            per_direccion = TBDireccion.Text;
            per_telefono = TBTelefono.Text;

            executed = objPer.updatePerson(per_id , per_nombres , per_apellidos , per_direccion , per_telefono);
            if (executed)
            {
                LblMsj.Text = " Se guardo exitosamente ";
                limpiarCajas();
                showPerson();
            }
            else
            {
                LblMsj.Text = " Error al guardar ";
            }


        }

        protected void GVPerson_SelectedIndexChanged(object sender, EventArgs e)
        {
            TBId.Text = GVPerson.SelectedRow.Cells[0].Text;
            TBNombre.Text = GVPerson.SelectedRow.Cells[1].Text;
            TBApellido.Text = GVPerson.SelectedRow.Cells[2].Text;
            TBDireccion.Text = GVPerson.SelectedRow.Cells[3].Text;
            TBTelefono.Text = GVPerson.SelectedRow.Cells[4].Text;
            
        }

        protected void GVPerson_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int id = Convert.ToInt32(GVPerson.DataKeys[e.RowIndex].Values[0]);
            
            executed = objPer.deletePerson(id);

            if (executed)
            {
                LblMsj.Text = "La persona se elimino exitosamente";
                GVPerson.EditIndex = -1;

                showPerson();
           
            }
            else
            {
                LblMsj.Text = "Error al eliminar persona";
            }

        }

        protected void GVPerson_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                e.Row.Cells[0].Visible = false;

            }
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Cells[0].Visible = false;

            }
        }
    }


}