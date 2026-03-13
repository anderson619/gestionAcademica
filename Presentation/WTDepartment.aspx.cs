using System;
using Logic;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Runtime.Remoting;

namespace Presentation
{
    public partial class WTDepartment : System.Web.UI.Page
    {
        private int v_id;
        private string dep_nombre;
        private int fK_profesor;
        private bool executed = false;

        DepartmentLogic objDep = new DepartmentLogic();
        TeacherLogic objTea = new TeacherLogic();  
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                TBId.Visible = false;
                showDepartment();
                showTeachertDDL();
            }
        }

        private void limpiarCajas()
        {
            TBId.Text = "";
            TBNombre.Text = "";
            DDLprofesor.SelectedIndex = 0;

        }

        public void showDepartment()
        {
            DataSet objData = new DataSet();
            objData = objDep.showDepartament();
            GVDep.DataSource = objData;
            GVDep.DataBind();
        }

        private void showTeachertDDL()
        {
            DDLprofesor.DataSource = objTea.showTeacherDDL();
            DDLprofesor.DataValueField = "pro_id";
            DDLprofesor.DataTextField = "des";
            DDLprofesor.DataBind();
            DDLprofesor.Items.Insert(0, "Seleccione");



        }

        protected void BtnSave_Click(object sender, EventArgs e)
        {
            dep_nombre = TBNombre.Text;
            fK_profesor = Convert.ToInt32(DDLprofesor.SelectedValue);
            
            executed = objDep.saveDepartment(dep_nombre , fK_profesor );

            if (executed)
            {
                LblMsj.Text = "Se guardo exitosamente ";
                limpiarCajas();
                showDepartment();

            }
            else
            {
                LblMsj.Text = "error al guardar";
            }
        }

        protected void BtnUpdate_Click(object sender, EventArgs e)
        {
            v_id = Convert.ToInt32(TBId.Text);
            dep_nombre = TBNombre.Text;
            fK_profesor = Convert.ToInt32(DDLprofesor.SelectedValue);

            executed = objDep.updateDepartment(v_id,dep_nombre, fK_profesor);

            if (executed)
            {
                LblMsj.Text = "Se guardo exitosamente ";
                limpiarCajas();
                showDepartment();

            }
            else
            {
                LblMsj.Text = "error al guardar";
            }
        }

        protected void GVDep_SelectedIndexChanged(object sender, EventArgs e)
        {
            TBId.Text = GVDep.SelectedRow.Cells[0].Text;
            TBNombre.Text = GVDep.SelectedRow.Cells[1].Text;
            DDLprofesor.SelectedValue = GVDep.SelectedRow.Cells[2].Text;
        }

        protected void GVDep_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int id = Convert.ToInt32(GVDep.DataKeys[e.RowIndex].Values[0]);
            executed = objDep.deleteDepartment(id);

            if (executed)
            {
                LblMsj.Text = "Se guardo exitosamente";
                GVDep.EditIndex = -1;

                showDepartment();
            }
            else
            {
                LblMsj.Text = "error al guardar";
            }
        }
        protected void GVDep_RowDataBound(object sender, GridViewRowEventArgs e)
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