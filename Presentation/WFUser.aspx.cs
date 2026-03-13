using Logic;
using SimpleCrypto;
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
    public partial class WFUser : System.Web.UI.Page
    {
        UserLogic objUser = new UserLogic();
        PersonLogic objPer = new PersonLogic();
     

        int user_id;
        string user_correo;
        string user_rol;
        string user_contrasena;
        string user_sal;
        string user_estado;
        string encrytedPassword;
        int fkpersona;
        private bool executed = false;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                TBId.Visible = false;
                TBSal.Visible = false;
                showUser();
                showPersonDDL();
                
            }
        }

        private void limpiarCajas()
        {
            TBId.Text = "";
            TBCorreo.Text = "";
            TBRol.Text = "";
            TBContraseña.Text = "";
            TBSal.Text = "";
            DDLEStado.SelectedIndex = 0;
            DDLpersona.SelectedIndex = 0;
        }

        public void showUser()
        {
            DataSet objData = new DataSet();
            objData = objUser.showUser();
            GVUser.DataSource = objData;
            GVUser.DataBind();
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
            
            ICryptoService cryptoService = new PBKDF2();    

            user_correo = TBCorreo.Text;
            user_rol = TBRol.Text;
            user_contrasena = TBContraseña.Text;
            user_sal = cryptoService.GenerateSalt();
            encrytedPassword = cryptoService.Compute(user_contrasena);
            user_estado = DDLEStado.SelectedValue;
            fkpersona = Convert.ToInt32(DDLpersona.SelectedValue);

            executed = objUser.saveUser(user_correo , user_rol , encrytedPassword, user_sal , user_estado , fkpersona);

            if (executed)
            {
                LblMsj.Text = "Se guardo exitosamente ";
                limpiarCajas();
                showUser();

            }
            else
            {
                LblMsj.Text = "error al guardar";
            }
        }

        protected void BtnUpdate_Click(object sender, EventArgs e)
        {
            ICryptoService cryptoService = new PBKDF2();

            user_id = Convert.ToInt32(TBId.Text);
            user_correo = TBCorreo.Text;
            user_rol = TBRol.Text;
            user_contrasena = TBContraseña.Text;
            user_sal = cryptoService.GenerateSalt();
            encrytedPassword = cryptoService.Compute(user_contrasena);
            user_estado = DDLEStado.SelectedValue;
            fkpersona = Convert.ToInt32(DDLpersona.SelectedValue);

            executed = objUser.updateUser(user_id ,user_correo, user_rol, encrytedPassword, user_sal, user_estado, fkpersona);

            if (executed)
            {
                LblMsj.Text = "Se guardo exitosamente ";
                limpiarCajas();
                showUser();

            }
            else
            {
                LblMsj.Text = "error al guardar";
            }
        }

        protected void GVUser_SelectedIndexChanged(object sender, EventArgs e)
        {
            TBSal.Visible = true;

            TBId.Text = GVUser.SelectedRow.Cells[0].Text;
            TBCorreo.Text = GVUser.SelectedRow.Cells[1].Text;
            TBRol.Text = GVUser.SelectedRow.Cells[2].Text;
            TBContraseña.Text = GVUser.SelectedRow.Cells[3].Text;
            TBSal.Text = GVUser.SelectedRow.Cells[4].Text;
            DDLEStado.SelectedValue = GVUser.SelectedRow.Cells[5].Text;
            DDLpersona.SelectedValue = GVUser.SelectedRow.Cells[6].Text;

        }

        protected void GVUser_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {

            int id = Convert.ToInt32(GVUser.DataKeys[e.RowIndex].Values[0]);
            executed = objUser.deleteUser(id);

            if (executed)
            {
                LblMsj.Text = "Se guardo exitosamente";
                GVUser.EditIndex = -1;

                showUser();
            }
            else
            {
                LblMsj.Text = "error al guardar";
            }
        }
        protected void GVUser_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.Header)
            {
                e.Row.Cells[0].Visible = false;
                e.Row.Cells[6].Visible = false;

            }
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Cells[0].Visible = false;
                e.Row.Cells[6].Visible = false;

            }
        }
    }
}