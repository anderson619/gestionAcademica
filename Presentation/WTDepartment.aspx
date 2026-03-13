<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="WTDepartment.aspx.cs" Inherits="Presentation.WTDepartment" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <section>
        <div class="row">
            <div class="col">
                <asp:Label ID="Label1" runat="server" Text="Departamento"></asp:Label>
                <asp:TextBox ID="TBId" runat="server" CssClass="form-control"></asp:TextBox><br />

                <asp:Label ID="Label2" runat="server" Text="Nombre: "></asp:Label>
                <asp:TextBox ID="TBNombre" runat="server" CssClass="form-control"></asp:TextBox><br />

                <asp:Label ID="Label3" runat="server" Text="Elige el profesor: "></asp:Label>
                <asp:DropDownList ID="DDLprofesor" runat="server" CssClass="form-select"></asp:DropDownList>
            </div>
            <div class="col">
                <br />
                <asp:Button ID="BtnSave" runat="server" class="btn btn-primary" Text="Guardar" OnClick="BtnSave_Click" />
                <asp:Button ID="BtnUpdate" runat="server" class="btn btn-success" Text="Actualizar" OnClick="BtnUpdate_Click" /><br />
                <asp:Label ID="LblMsj" runat="server" Text=""></asp:Label>
            </div>
        </div>
        <br />
        <div class="row">
            <div class="col">
                <asp:GridView ID="GVDep" runat="server" class="table table-hover" DataKeyNames="dep_id" OnRowDeleting="GVDep_RowDeleting" OnSelectedIndexChanged="GVDep_SelectedIndexChanged" AutoGenerateColumns="False" OnRowDataBound="GVDep_RowDataBound">
                    <Columns>

                        <asp:BoundField DataField="dep_id" HeaderText="ID" />
                        <asp:BoundField DataField="dep_nombre" HeaderText="NOMBRE" />
                        <asp:BoundField DataField="tbl_profesor_pro_id" HeaderText="FKPROFESOR" />
                        <asp:BoundField DataField="des" HeaderText="DESCRIPCION" />

                        <asp:CommandField ShowSelectButton="True" />
                        <asp:CommandField ShowDeleteButton="True" ItemStyle-ForeColor="Red"/>
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </section>
</asp:Content>
