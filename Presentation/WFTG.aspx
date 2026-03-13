<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="WFTG.aspx.cs" Inherits="Presentation.WFTGorm1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <section class="container-fluid mt-4">
        <div class="row g-3">
            <!-- Columna izquierda: Datos TeacherGroup -->
            <div class="col-md-4">  
                <div class="mb-3">
                    <asp:Label ID="Label1" runat="server" Text="TeacherGroup:  "></asp:Label>
                    <asp:TextBox ID="TBId" runat="server" CssClass="form-control"></asp:TextBox>
                </div>

                <div class="mb-3">
                    <asp:Label ID="Label2" runat="server" Text="Fecha: "></asp:Label>
                    <asp:TextBox ID="TBFecha" runat="server" CssClass="form-control"></asp:TextBox>
                </div>

                <div class="mb-3">
                    <asp:Label ID="Label3" runat="server" Text="Descripcion: "></asp:Label>
                    <asp:TextBox ID="TBDescription" runat="server" CssClass="form-control"></asp:TextBox>
                </div>
            </div>

            <!-- Columna central: Selección Grupo y Profesor -->
            <div class="col-md-4">
                <div class="mb-3">
                    <asp:Label ID="Label4" runat="server" Text="Seleccione el grupo: "></asp:Label>
                    <asp:DropDownList ID="DDLGrupo" runat="server" CssClass="form-select"></asp:DropDownList>
                </div>

                <div class="mb-3">
                    <asp:Label ID="Label5" runat="server" Text="Seleccione el profesor: "></asp:Label>
                    <asp:DropDownList ID="DDLprofesor" runat="server" CssClass="form-select"></asp:DropDownList>
                </div>
            </div>

            <!-- Columna derecha: Botones -->
            <div class="col-md-4 d-flex flex-column justify-content-center">
                <div class="mb-2">
                    <asp:Button ID="BtnSave" runat="server" CssClass="btn btn-primary w-100" Text="Guardar" OnClick="BtnSave_Click" />
                </div>

                <div class="mb-2">
                    <asp:Button ID="BtnUpdate" runat="server" CssClass="btn btn-success w-100" Text="Actualizar" OnClick="BtnUpdate_Click" />
                </div>

                <div>
                    <asp:Label ID="LblMsj" runat="server" CssClass="text-danger"></asp:Label>
                </div>
            </div>
        </div>

        <!-- GridView -->
        <div class="row mt-4">
            <div class="col">
                <asp:GridView ID="GVTG" runat="server"
                    class="table table-hover table-bordered"
                    DataKeyNames="gru_pro_id"
                    OnSelectedIndexChanged="GVTG_SelectedIndexChanged"
                    OnRowDeleting="GVTG_RowDeleting"
                    AutoGenerateColumns="False"
                    OnRowDataBound="GVTG_RowDataBound">
                    <Columns>
                        <asp:BoundField DataField="gru_pro_id" HeaderText="ID" />
                        <asp:BoundField DataField="fecha" HeaderText="FECHA" />
                        <asp:BoundField DataField="descripcion" HeaderText="DESCRIPCION" />
                        <asp:BoundField DataField="tbl_grupo_gru_id" HeaderText="FKGRUPO" />
                        <asp:BoundField DataField="gru_nombre" HeaderText="NOMBRE GRUPO" />
                        <asp:BoundField DataField="tbl_profesor_pro_id" HeaderText="FKPROFESOR" />
                        <asp:BoundField DataField="des" HeaderText="DESCRIPCION PROFESOR" />

                        <asp:CommandField ShowSelectButton="True" />
                        <asp:CommandField ShowDeleteButton="True" ItemStyle-ForeColor="Red" />
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </section>
</asp:Content>
