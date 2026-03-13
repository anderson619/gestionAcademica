using Logic;
using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.Remoting;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Presentation
{
    public partial class WFTeacher : System.Web.UI.Page
    {
        private int v_id;
        private string pro_especialidad;
        private int fk_persona_id;
        private bool executed = false;

        TeacherLogic objTea = new TeacherLogic();
        PersonLogic objPer = new PersonLogic();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                TBId.Visible = false;
                showTeacher();
                showPersonDDL();
            }


        }

        private void limpiarCajas()
        {
            TBId.Text = "";
            TBEspecialidad.Text = "";
            DDLpersona.SelectedIndex = 0;

        }

        public void showTeacher()
        {
            DataSet objData = new DataSet();
            objData = objTea.showTeacher();
            GVTeacher.DataSource = objData;
            GVTeacher.DataBind();

        }

        private void showPersonDDL()
        {
            DDLpersona.DataSource = objPer.showPersonDDL();
            DDLpersona.DataValueField = "per_id";
            DDLpersona.DataTextField = "nombres";
            DDLpersona.DataBind();
            DDLpersona.Items.Insert(0, "Seleccione");
            
        }

        protected void BtnSave_Click(object sender, EventArgs e)
        {
            pro_especialidad = TBEspecialidad.Text;
            fk_persona_id = Convert.ToInt32(DDLpersona.SelectedValue);

            executed = objTea.saveTeacher(pro_especialidad , fk_persona_id);

            if (executed)
            {
                LblMsj.Text = "Se guardo exitosamente ";
                limpiarCajas();
                showTeacher();

            }
            else
            {
                LblMsj.Text = "error al guardar";
            }
        }

        protected void BtnUpdate_Click(object sender, EventArgs e)
        {
            v_id = Convert.ToInt32(TBId.Text);
            pro_especialidad = TBEspecialidad.Text;
            fk_persona_id = Convert.ToInt32(DDLpersona.SelectedValue);

            executed = objTea.updateTeacher(v_id,pro_especialidad, fk_persona_id);

            if (executed)
            {
                LblMsj.Text = "Se guardo exitosamente ";
                limpiarCajas();
                showTeacher();

            }
            else
            {
                LblMsj.Text = "error al guardar";
            }
        }

        protected void GVTeacher_SelectedIndexChanged(object sender, EventArgs e)
        {
            TBId.Text = GVTeacher.SelectedRow.Cells[0].Text;
            TBEspecialidad.Text = GVTeacher.SelectedRow.Cells[1].Text;
            DDLpersona.SelectedValue = GVTeacher.SelectedRow.Cells[2].Text;
            
        }

        protected void GVTeacher_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int id = Convert.ToInt32(GVTeacher.DataKeys[e.RowIndex].Values[0]);
            executed = objTea.deleteTeacher(id);

            if (executed)
            {
                LblMsj.Text = "Se guardo exitosamente";
                GVTeacher.EditIndex = -1;

                showTeacher();
            }
            else
            {
                LblMsj.Text = "error al guardar";
            }
        }

        protected void GVTeacher_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                e.Row.Cells[0].Visible = false;
                e.Row.Cells[2].Visible = false;

            }
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Cells[0].Visible = false;
                e.Row.Cells[2].Visible = false;

            }
        }
    }
}