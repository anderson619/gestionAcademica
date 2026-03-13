<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="WFAlumn.aspx.cs" Inherits="Presentation.WFAlumnaspx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <section class="container py-4">

        <div class="card shadow">

            <div class="card-header bg-primary text-white">
                <h4 class="mb-0">Gestión de Estudiantes</h4>
            </div>

            <div class="card-body">

                <div class="row g-3">

                    <!-- COLUMNA FORMULARIO -->
                    <div class="col-md-6">

                        <asp:Label ID="Label1" runat="server" Text="Estudiante"></asp:Label>
                        <asp:TextBox ID="TBId" runat="server" CssClass="form-control"></asp:TextBox>

                        <asp:Label ID="Label2" runat="server" Text="Título académico" CssClass="mt-2"></asp:Label>
                        <asp:TextBox ID="TBTitulo" runat="server"
                            CssClass="form-control"
                            placeholder="Título académico"></asp:TextBox>

                        <asp:Label ID="Label3" runat="server" Text="Seleccione persona" CssClass="mt-2"></asp:Label>
                        <asp:DropDownList ID="DDLpersona"
                            runat="server"
                            CssClass="form-select"
                            OnSelectedIndexChanged="DDLpersona_SelectedIndexChanged">
                        </asp:DropDownList>

                    </div>

                    <!-- COLUMNA BOTONES -->
                    <div class="col-md-6 d-flex flex-column justify-content-center">

                        <div>

                            <asp:Button ID="BtnSave"
                                runat="server"
                                CssClass="btn btn-primary me-2"
                                Text="Guardar"
                                OnClick="BtnSave_Click" />

                            <asp:Button ID="BtnUpdate"
                                runat="server"
                                CssClass="btn btn-success"
                                Text="Actualizar"
                                OnClick="BtnUpdate_Click" />

                        </div>

                        <div class="mt-3">

                            <asp:Label ID="LblMsj" runat="server"></asp:Label>

                        </div>

                    </div>

                </div>

            </div>

        </div>

        <!-- TABLA -->

        <div class="card shadow mt-4">

            <div class="card-header">
                <h5 class="mb-0">Lista de Estudiantes</h5>
            </div>

            <div class="card-body">

                <div class="table-responsive">

                    <asp:GridView ID="GVStudent"
                        runat="server"
                        CssClass="table table-hover table-striped"
                        DataKeyNames="alu_id"
                        AutoGenerateColumns="False"
                        OnRowDeleting="GVStudent_RowDeleting"
                        OnSelectedIndexChanged="GVStudent_SelectedIndexChanged"
                        OnRowDataBound="GVStudent_RowDataBound">

                        <Columns>

                            <asp:BoundField DataField="alu_id" HeaderText="ID" />
                            <asp:BoundField DataField="alu_titulo_academico" HeaderText="TÍTULO ACADÉMICO" />
                            <asp:BoundField DataField="tbl_persona_per_id" HeaderText="FK PERSONA" />
                            <asp:BoundField DataField="des" HeaderText="NOMBRE Y APELLIDO" />

                            <asp:CommandField ShowSelectButton="True" />
                            <asp:CommandField ShowDeleteButton="True" ItemStyle-ForeColor="Red" />

                        </Columns>

                    </asp:GridView>

                </div>

            </div>

        </div>

    </section>

</asp:Content>
