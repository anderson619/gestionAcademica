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
    public partial class WFAlumnGroup : System.Web.UI.Page
    {

        private int v_id;
        private string descripcion, estado;
        private int fk_estudiante_id, fk_grupo_id;
        private bool executed = false;

        AlumnGroupLogic objAlGru = new AlumnGroupLogic();
        AlumnLogic objStu = new AlumnLogic();
        GroupLogic objGru = new GroupLogic();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                TBId.Visible = false;
                showAlumnGroup();
                showStudentDDL();
                showGroupDDL();

            }
        }

        private void limpiarCajas()
        {
            TBId.Text = "";
            TBDescripcion.Text = "";
            TBEstado.Text = "";
            DDLEstudiante.SelectedIndex = 0;
            DDLGrupo.SelectedIndex = 0;

        }

        public void showAlumnGroup()
        {
            DataSet objData = new DataSet();
            objData = objAlGru.showAlumnGroup();
            GVAlumnGroup.DataSource = objData;
            GVAlumnGroup.DataBind();
        }

        private void showStudentDDL()
        {
            DDLEstudiante.DataSource = objStu.showStudentDDL();
            DDLEstudiante.DataValueField = "alu_id";
            DDLEstudiante.DataTextField = "des";
            DDLEstudiante.DataBind();
            DDLEstudiante.Items.Insert(0, "Seleccione");
        }

        private void showGroupDDL()
        {
            DDLGrupo.DataSource = objGru.showGroupDDL();
            DDLGrupo.DataValueField = "gru_id";
            DDLGrupo.DataTextField = "gru_nombre";
            DDLGrupo.DataBind();
            DDLGrupo.Items.Insert(0, "Seleccione");
        }

       

        protected void BtnSave_Click(object sender, EventArgs e)
        {
            descripcion = TBDescripcion.Text;
            estado = TBEstado.Text;
            fk_grupo_id = Convert.ToInt32(DDLGrupo.SelectedValue);
            fk_estudiante_id = Convert.ToInt32(DDLEstudiante.SelectedValue);
            executed = objAlGru.saveAlumnGroup(descripcion, estado, fk_grupo_id, fk_estudiante_id);

            if (executed)
            {
                LblMsj.Text = "Se guardo exitosamente ";
                limpiarCajas();
                showAlumnGroup();

            }
            else
            {
                LblMsj.Text = "error al guardar";
            }
        }

        protected void BtnUpdate_Click(object sender, EventArgs e)
        {
            v_id = Convert.ToInt32(TBId.Text);
            descripcion = TBDescripcion.Text;
            estado = TBEstado.Text;
            fk_grupo_id = Convert.ToInt32(DDLGrupo.SelectedValue);
            fk_estudiante_id = Convert.ToInt32(DDLEstudiante.SelectedValue);
            executed = objAlGru.updateAlumnGroup(v_id, descripcion, estado, fk_grupo_id, fk_estudiante_id);

            if (executed)
            {
                LblMsj.Text = "Se guardo exitosamente ";
                limpiarCajas();
                showAlumnGroup();

            }
            else
            {
                LblMsj.Text = "error al guardar";
            }
        }

        protected void GVAlumnGroup_SelectedIndexChanged(object sender, EventArgs e)
        {
            TBId.Text = GVAlumnGroup.SelectedRow.Cells[0].Text;
            TBDescripcion.Text = GVAlumnGroup.SelectedRow.Cells[1].Text;
            TBEstado.Text = GVAlumnGroup.SelectedRow.Cells[2].Text;
            DDLEstudiante.SelectedValue = GVAlumnGroup.SelectedRow.Cells[5].Text;
            DDLGrupo.SelectedValue = GVAlumnGroup.SelectedRow.Cells[3].Text;
        }

        protected void GVAlumnGroup_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int id = Convert.ToInt32(GVAlumnGroup.DataKeys[e.RowIndex].Values[0]);
            executed = objAlGru.deleteAlumnGroup(id);

            if (executed)
            {
                LblMsj.Text = "Se elimno exitosamente";
                GVAlumnGroup.EditIndex = -1;

                showAlumnGroup();
            }
            else
            {
                LblMsj.Text = "error al eliminar";
            }
        }
        protected void GVAlumnGroup_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                e.Row.Cells[0].Visible = false;
                e.Row.Cells[3].Visible = false;
                e.Row.Cells[5].Visible = false;

            }
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Cells[0].Visible = false;
                e.Row.Cells[3].Visible = false;
                e.Row.Cells[5].Visible = false;

            }
        }

    }
}