<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="WFUser.aspx.cs" Inherits="Presentation.WFUser" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <section class="container py-4">

        <div class="card shadow">

            <div class="card-header bg-primary text-white">
                <h4 class="mb-0">Gestión de Usuarios</h4>
            </div>

            <div class="card-body">

                <div class="row g-3">

                    <!-- COLUMNA 1 -->
                    <div class="col-md-4">

                        <asp:Label ID="Label1" runat="server" Text="Usuario"></asp:Label>
                        <asp:TextBox ID="TBId" runat="server" CssClass="form-control"></asp:TextBox>

                        <asp:Label ID="Label2" runat="server" Text="Correo" CssClass="mt-2"></asp:Label>
                        <asp:TextBox ID="TBCorreo" runat="server" CssClass="form-control"></asp:TextBox>

                        <asp:Label ID="Label3" runat="server" Text="Rol" CssClass="mt-2"></asp:Label>
                        <asp:TextBox ID="TBRol" runat="server" CssClass="form-control"></asp:TextBox>

                    </div>

                    <!-- COLUMNA 2 -->
                    <div class="col-md-4">

                        <asp:Label ID="Label4" runat="server" Text="Contraseña"></asp:Label>
                        <asp:TextBox ID="TBContraseña" runat="server" CssClass="form-control"></asp:TextBox>

                        <asp:Label ID="Label5" runat="server" Text="Salt" CssClass="mt-2"></asp:Label>
                        <asp:TextBox ID="TBSal" runat="server" CssClass="form-control"></asp:TextBox>

                    </div>

                    <!-- COLUMNA 3 -->
                    <div class="col-md-4">

                        <asp:Label ID="Label6" runat="server" Text="Estado"></asp:Label>
                        <asp:DropDownList ID="DDLEStado" runat="server" CssClass="form-select">
                            <asp:ListItem Value="0" Text="Seleccione" />
                            <asp:ListItem Value="Activo" Text="Activo" />
                            <asp:ListItem Value="Inactivo" Text="Inactivo" />
                        </asp:DropDownList>

                        <asp:Label ID="Label7" runat="server" Text="Persona" CssClass="mt-2"></asp:Label>
                        <asp:DropDownList ID="DDLpersona" runat="server" CssClass="form-select"></asp:DropDownList>

                    </div>

                </div>

                <!-- BOTONES -->
                <div class="mt-4">

                    <asp:Button ID="BtnSave" runat="server" CssClass="btn btn-primary me-2"
                        Text="Guardar" OnClick="BtnSave_Click" />

                    <asp:Button ID="BtnUpdate" runat="server" CssClass="btn btn-success"
                        Text="Actualizar" OnClick="BtnUpdate_Click" />

                </div>

                <div class="mt-2">
                    <asp:Label ID="LblMsj" runat="server"></asp:Label>
                </div>

            </div>

        </div>

        <!-- TABLA -->

        <div class="card shadow mt-4">

            <div class="card-header">
                <h5 class="mb-0">Lista de Usuarios</h5>
            </div>

            <div class="card-body">

                <div class="table-responsive">

                    <asp:GridView ID="GVUser" runat="server"
                        CssClass="table table-hover table-striped"
                        DataKeyNames="usu_id"
                        AutoGenerateColumns="False"
                        OnRowDeleting="GVUser_RowDeleting"
                        OnSelectedIndexChanged="GVUser_SelectedIndexChanged"
                        OnRowDataBound="GVUser_RowDataBound">

                        <Columns>

                            <asp:BoundField DataField="usu_id" HeaderText="ID" />
                            <asp:BoundField DataField="usu_correo" HeaderText="EMAIL" />
                            <asp:BoundField DataField="usu_rol" HeaderText="ROL" />
                            <asp:BoundField DataField="usu_contrasena" HeaderText="CONTRASEÑA" />
                            <asp:BoundField DataField="usu_salt" HeaderText="SALT" />
                            <asp:BoundField DataField="usu_estado" HeaderText="ESTADO" />
                            <asp:BoundField DataField="tbl_persona_per_id" HeaderText="FK PERSONA" />
                            <asp:BoundField DataField="des" HeaderText="PERSONA" />

                            <asp:CommandField ShowSelectButton="True" />
                            <asp:CommandField ShowDeleteButton="True" ItemStyle-ForeColor="Red" />

                        </Columns>

                    </asp:GridView>

                </div>

            </div>

        </div>

    </section>

</asp:Content>
