using System;
using Logic;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Runtime.Remoting;
using System.CodeDom.Compiler;

namespace Presentation
{
    public partial class WFTGorm1 : System.Web.UI.Page
    {
        TeacherGroupLogic objTG = new TeacherGroupLogic();
        GroupLogic objGru = new GroupLogic();
        TeacherLogic objTea = new TeacherLogic();

        int v_id;
        DateTime fecha;
        string descripcion;
        int grupo_id;
        int profesor_id;
        private bool executed = false;


        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                TBId.Visible = false;
                showTeacherGroup();
                DDLGroup();
                DDLTeacher();

            }
        }

        private void limpiarCajas()
        {
            TBId.Text = "";
            TBFecha.Text = "";
            TBDescription.Text = "";
            DDLGrupo.SelectedIndex = 0;
            DDLprofesor.SelectedIndex = 0;


        }

        public void showTeacherGroup()
        {
            DataSet objData = new DataSet();
            objData = objTG.showTeacherGroup();
            GVTG.DataSource = objData;
            GVTG.DataBind();

        }

        public void DDLGroup()
        {
            DDLGrupo.DataSource = objGru.showGroupDDL();
            DDLGrupo.DataValueField = "gru_id";
            DDLGrupo.DataTextField = "gru_nombre";
            DDLGrupo.DataBind();
            DDLGrupo.Items.Insert(0, "Seleccione");

        }

        public void DDLTeacher()
        {
            DDLprofesor.DataSource = objTea.showTeacherDDL();
            DDLprofesor.DataValueField = "pro_id";
            DDLprofesor.DataTextField = "des";
            DDLprofesor.DataBind();
            DDLprofesor.Items.Insert(0, "Seleccione");


        }


        protected void BtnSave_Click(object sender, EventArgs e)
        {

            fecha = Convert.ToDateTime(TBFecha.Text);
            descripcion = TBDescription.Text;
            grupo_id = Convert.ToInt32(DDLGrupo.SelectedValue);
            profesor_id = Convert.ToInt32(DDLprofesor.SelectedValue);

            executed = objTG.saveTeacherGroup(fecha, descripcion, grupo_id, profesor_id);

            if (executed)
            {
                LblMsj.Text = "Se guardo exitosamente ";
                limpiarCajas();
                showTeacherGroup();

            }
            else
            {
                LblMsj.Text = "error al guardar";
            }
        }

        protected void BtnUpdate_Click(object sender, EventArgs e)
        {

            v_id = Convert.ToInt32(TBId.Text);
            fecha = Convert.ToDateTime(TBFecha.Text);
            descripcion = TBDescription.Text;
            grupo_id = Convert.ToInt32(DDLGrupo.SelectedValue);
            profesor_id = Convert.ToInt32(DDLprofesor.SelectedValue);

            executed = objTG.updateTeacherGroup(v_id, fecha, descripcion, grupo_id, profesor_id);

            if (executed)
            {
                LblMsj.Text = "Se guardo exitosamente ";
                limpiarCajas();
                showTeacherGroup();

            }
            else
            {
                LblMsj.Text = "error al guardar";
            }
        }

        protected void GVTG_SelectedIndexChanged(object sender, EventArgs e)
        {


            string valorDeDato = Convert.ToString(GVTG.SelectedRow.Cells[1].Text);

            string cadenaCombinada = string.Join("", valorDeDato.Take(10));

            TBId.Text = GVTG.SelectedRow.Cells[0].Text;
            TBFecha.Text = cadenaCombinada;
            TBDescription.Text = GVTG.SelectedRow.Cells[2].Text;
            DDLGrupo.SelectedValue = GVTG.SelectedRow.Cells[3].Text;
            DDLprofesor.SelectedValue = GVTG.SelectedRow.Cells[5].Text;


        }


        protected void GVTG_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int id = Convert.ToInt32(GVTG.DataKeys[e.RowIndex].Values[0]);
            executed = objTG.deleteTeacherGroup(id);

            if (executed)
            {
                LblMsj.Text = "Se guardo exitosamente";
                GVTG.EditIndex = -1;

                showTeacherGroup();
            }
            else
            {
                LblMsj.Text = "error al guardar";
            }
        }

        protected void GVTG_RowDataBound(object sender, GridViewRowEventArgs e)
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