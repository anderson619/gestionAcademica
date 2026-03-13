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
    public partial class WFSubject : System.Web.UI.Page
    {

        private int v_id, asi_num_creditos, fk_gru_id;
        private string asi_codigo, asi_nombre;
        private bool executed = false;

        SubjectLogic objSub = new SubjectLogic();
        GroupLogic objGru = new GroupLogic();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                TBId.Visible = false;
                showSubject();
                showGroupDDL();
            }
        }
        private void limpiarCajas()
        {
            TBId.Text = "";
            TBCodigo.Text = "";
            TBNombre.Text = "";
            TBCreditos.Text = "";
            DDLgrupo.SelectedIndex = 0;
        }

        public void showSubject()
        {
            DataSet objshow = new DataSet();
            objshow = objSub.showSubject();
            GVSubject.DataSource = objshow;
            GVSubject.DataBind();
        }

        private void showGroupDDL()
        {
            DDLgrupo.DataSource = objGru.showGroupDDL();
            DDLgrupo.DataValueField = "gru_id";
            DDLgrupo.DataTextField = "gru_nombre";
            DDLgrupo.DataBind();
            DDLgrupo.Items.Insert(0, "Seleccione");

        }



        protected void BtnSave_Click(object sender, EventArgs e)
        {
            asi_codigo = TBCodigo.Text;
            asi_nombre = TBNombre.Text;
            asi_num_creditos = Convert.ToInt32(TBCreditos.Text);
            fk_gru_id = Convert.ToInt32(DDLgrupo.SelectedValue);

            executed = objSub.saveSubject(asi_codigo, asi_nombre, asi_num_creditos, fk_gru_id);

            if (executed)
            {
                LblMsj.Text = "Se guardo exitosamente ";
                limpiarCajas();
                showSubject();

            }
            else
            {
                LblMsj.Text = "error al guardar";
            }
        }

        protected void BtnUpdate_Click(object sender, EventArgs e)
        {
            v_id = Convert.ToInt32(TBId.Text);
            asi_codigo = TBCodigo.Text;
            asi_nombre = TBNombre.Text;
            asi_num_creditos = Convert.ToInt32(TBCreditos.Text);
            fk_gru_id = Convert.ToInt32(DDLgrupo.SelectedValue);

            executed = objSub.updateSubject(v_id, asi_codigo, asi_nombre, asi_num_creditos, fk_gru_id);

            if (executed)
            {
                LblMsj.Text = "Se actualizo exitosamente ";
                limpiarCajas();
                showSubject();

            }
            else
            {
                LblMsj.Text = "error al actualizar";
            }
        }

        protected void GVSubject_SelectedIndexChanged(object sender, EventArgs e)
        {
            TBId.Text = GVSubject.SelectedRow.Cells[0].Text;
            TBCodigo.Text = GVSubject.SelectedRow.Cells[1].Text;
            TBNombre.Text = GVSubject.SelectedRow.Cells[2].Text;
            TBCreditos.Text = GVSubject.SelectedRow.Cells[3].Text;
            DDLgrupo.SelectedValue = GVSubject.SelectedRow.Cells[4].Text;

        }

        protected void GVSubject_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int id = Convert.ToInt32(GVSubject.DataKeys[e.RowIndex].Values[0]);
            executed = objSub.deleteSubject(id);

            if (executed)
            {
                LblMsj.Text = "Se elimino exitosamente";
                GVSubject.EditIndex = -1;

                showSubject();
            }
            else
            {
                LblMsj.Text = "error al eliminar";
            }
        }

        protected void GVSubject_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                e.Row.Cells[0].Visible = false;
                e.Row.Cells[4].Visible = false;

            }
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Cells[0].Visible = false;
                e.Row.Cells[4].Visible = false;

            }
        }
    }
}