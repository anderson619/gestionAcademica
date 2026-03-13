using Logic;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.Remoting;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Presentation
{
    public partial class WFGroupaspx : System.Web.UI.Page
    {
        private int gru_id;
        private string gru_nombre;
        private int gru_cupo;
        private bool executed = false;

        GroupLogic objGru = new GroupLogic();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                TBId.Visible = false;
                showGroup();
            }

        }

        private void limpiarCajas()
        {
            TBId.Text = "";
            TBNombre.Text = "";
            TBCupo.Text = "";
            
        }

        public void showGroup()
        {
            DataSet objData = new DataSet();
            objData = objGru.showGroup();
            GVGrupo.DataSource = objData;
            GVGrupo.DataBind();

        }

        protected void BtnSave_Click(object sender, EventArgs e)
        {
            gru_nombre = TBNombre.Text;
            gru_cupo = Convert.ToInt32(TBCupo.Text);

            executed = objGru.saveGroup(gru_nombre, gru_cupo);

            if (executed)
            {
                LblMsj.Text = "Se guardo exitosamente ";
                limpiarCajas();
                showGroup();

            }
            else
            {
                LblMsj.Text = "error al guardar";
            }
        }

        protected void BtnUpdate_Click(object sender, EventArgs e)
        {
            gru_id = Convert.ToInt32(TBId.Text);
            gru_nombre = TBNombre.Text;
            gru_cupo = Convert.ToInt32(TBCupo.Text);

            executed = objGru.updateGroup(gru_id , gru_nombre, gru_cupo);

            if (executed)
            {
                LblMsj.Text = "Se guardo exitosamente ";
                limpiarCajas();
                showGroup();

            }
            else
            {
                LblMsj.Text = "error al guardar";
            }
        }

        protected void GVGrupo_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int id = Convert.ToInt32(GVGrupo.DataKeys[e.RowIndex].Values[0]);

            executed = objGru.deleteGroup(id);

            if (executed)
            {
                LblMsj.Text = "La persona se elimino exitosamente";
                GVGrupo.EditIndex = -1;

                showGroup();

            }
            else
            {
                LblMsj.Text = "Error al eliminar persona";
            }

        }

        protected void GVGrupo_SelectedIndexChanged(object sender, EventArgs e)
        {
            TBId.Text = GVGrupo.SelectedRow.Cells[0].Text;
            TBNombre.Text = GVGrupo.SelectedRow.Cells[1].Text;
            TBCupo.Text = GVGrupo.SelectedRow.Cells[2].Text;
            
        }

        protected void GVGrupo_RowDataBound(object sender, GridViewRowEventArgs e)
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