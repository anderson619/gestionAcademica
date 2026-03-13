<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="WFPerson.aspx.cs" Inherits="Presentation.WTPerson" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <section class="container-fluid mt-4">
        <div class="row g-3">
            <!-- Columna izquierda: Datos Persona -->
            <div class="col-md-4">
                <div class="mb-3">
                    <asp:Label ID="Label1" runat="server" Text="Persona: "></asp:Label>
                    <asp:TextBox ID="TBId" runat="server" CssClass="form-control"></asp:TextBox>
                </div>

                <div class="mb-3">
                    <asp:Label ID="Label2" runat="server" Text="Nombre: "></asp:Label>
                    <asp:TextBox ID="TBNombre" runat="server" CssClass="form-control"></asp:TextBox>
                </div>

                <div class="mb-3">
                    <asp:Label ID="Label4" runat="server" Text="Apellido: "></asp:Label>
                    <asp:TextBox ID="TBApellido" runat="server" CssClass="form-control"></asp:TextBox>
                </div>
            </div>

            <!-- Columna central: Dirección y Teléfono -->
            <div class="col-md-4">
                <div class="mb-3">
                    <asp:Label ID="Label5" runat="server" Text="Dirección: "></asp:Label>
                    <asp:TextBox ID="TBDireccion" runat="server" CssClass="form-control"></asp:TextBox>
                </div>

                <div class="mb-3">
                    <asp:Label ID="Label6" runat="server" Text="Teléfono: "></asp:Label>
                    <asp:TextBox ID="TBTelefono" runat="server" CssClass="form-control"></asp:TextBox>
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
                <asp:GridView ID="GVPerson" runat="server"
                    class="table table-hover table-bordered"
                    DataKeyNames="per_id"
                    OnRowDeleting="GVPerson_RowDeleting"
                    OnSelectedIndexChanged="GVPerson_SelectedIndexChanged"
                    AutoGenerateColumns="False"
                    OnRowDataBound="GVPerson_RowDataBound">
                    <Columns>
                        <asp:BoundField DataField="per_id" HeaderText="ID" />
                        <asp:BoundField DataField="per_nombres" HeaderText="NOMBRES" />
                        <asp:BoundField DataField="per_apellidos" HeaderText="APELLIDOS" />
                        <asp:BoundField DataField="per_direccion" HeaderText="DIRECCIÓN" />
                        <asp:BoundField DataField="per_telefono" HeaderText="TELÉFONO" />

                        <asp:CommandField ShowSelectButton="True" />
                        <asp:CommandField ShowDeleteButton="True" ItemStyle-ForeColor="Red" />
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </section>

</asp:Content>
