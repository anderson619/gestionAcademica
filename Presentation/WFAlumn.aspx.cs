using Logic;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Presentation
{
    public partial class WFAlumnaspx : System.Web.UI.Page
    {
        private int v_id;
        private string stu_titulo;
        private int fk_persona_id;
        private bool executed = false;

        AlumnLogic objALu = new AlumnLogic();
        PersonLogic objPer = new PersonLogic();
       
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                TBId.Visible = false;
                showStudent();
                showPersonDDL();
            }
        }

        private void limpiarCajas()
        {
            TBId.Text = "";
            TBTitulo.Text = "";
            DDLpersona.SelectedIndex = 0;
        }
        public void showStudent()
        {
            DataSet objData = new DataSet();
            objData = objALu.showStudent();
            GVStudent.DataSource = objData;
            GVStudent.DataBind();
        }

        private void showPersonDDL()
        {
            DDLpersona.DataSource = objPer.showPersonDDL();
            DDLpersona.DataValueField = "per_id";
            DDLpersona.DataTextField = "nombres";
            DDLpersona.DataBind();
            DDLpersona.Items.Insert(0, "Seleccione");

        }

        protected void DDLpersona_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void BtnSave_Click(object sender, EventArgs e)
        {
            stu_titulo = TBTitulo.Text;
            fk_persona_id = Convert.ToInt32(DDLpersona.SelectedValue);

            executed = objALu.saveStudent(stu_titulo, fk_persona_id);

            if (executed)
            {
                LblMsj.Text = "Se guardo exitosamente ";
                limpiarCajas();
                showStudent();

            }
            else
            {
                LblMsj.Text = "error al guardar";
            }
        }

        protected void BtnUpdate_Click(object sender, EventArgs e)
        {
            v_id = Convert.ToInt32(TBId.Text);
            stu_titulo = TBTitulo.Text;
            fk_persona_id = Convert.ToInt32(DDLpersona.SelectedValue);
            executed = objALu.updateStudent(v_id, stu_titulo, fk_persona_id);

            if (executed)
            {
                LblMsj.Text = "Se actualizo exitosamente ";
                limpiarCajas();
                showStudent();

            }
            else
            {
                LblMsj.Text = "error al actualizar";
            }
        }

        protected void GVStudent_SelectedIndexChanged(object sender, EventArgs e)
        {
            TBId.Text = GVStudent.SelectedRow.Cells[0].Text;
            TBTitulo.Text = GVStudent.SelectedRow.Cells[1].Text;
            DDLpersona.SelectedValue = GVStudent.SelectedRow.Cells[2].Text;
        }

        protected void GVStudent_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int id = Convert.ToInt32(GVStudent.DataKeys[e.RowIndex].Values[0]);
            executed = objALu.deleteStudent(id);

            if (executed)
            {
                LblMsj.Text = "Se elimino exitosamente";
                GVStudent.EditIndex = -1;

                showStudent();
            }
            else
            {
                LblMsj.Text = "error al eliminar";
            }
        }

        protected void GVStudent_RowDataBound(object sender, GridViewRowEventArgs e)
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