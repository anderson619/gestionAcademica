<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="WFAlumnGroup.aspx.cs" Inherits="Presentation.WFAlumnGroup" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <section class="container py-4">

        <div class="card shadow">

            <div class="card-header bg-primary text-white">
                <h4 class="mb-0">Gestión Alumno - Grupo</h4>
            </div>

            <div class="card-body">

                <div class="row g-3">

                    <!-- COLUMNA 1 -->
                    <div class="col-md-4">

                        <asp:Label ID="Label1" runat="server" Text="ID"></asp:Label>
                        <asp:TextBox ID="TBId" runat="server" CssClass="form-control"></asp:TextBox>

                        <asp:Label ID="Label2" runat="server" Text="Descripción" CssClass="mt-2"></asp:Label>
                        <asp:TextBox ID="TBDescripcion" runat="server" CssClass="form-control"></asp:TextBox>

                        <asp:Label ID="Label3" runat="server" Text="Estado" CssClass="mt-2"></asp:Label>
                        <asp:TextBox ID="TBEstado" runat="server" CssClass="form-control"></asp:TextBox>

                    </div>

                    <!-- COLUMNA 2 -->
                    <div class="col-md-4">

                        <asp:Label ID="Label4" runat="server" Text="Seleccione grupo"></asp:Label>
                        <asp:DropDownList ID="DDLGrupo" runat="server" CssClass="form-select"></asp:DropDownList>

                        <asp:Label ID="Label5" runat="server" Text="Seleccione estudiante" CssClass="mt-2"></asp:Label>
                        <asp:DropDownList ID="DDLEstudiante" runat="server" CssClass="form-select"></asp:DropDownList>

                    </div>

                    <!-- COLUMNA 3 BOTONES -->
                    <div class="col-md-4 d-flex flex-column justify-content-center">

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
                <h5 class="mb-0">Lista Alumno - Grupo</h5>
            </div>

            <div class="card-body">

                <div class="table-responsive">

                    <asp:GridView ID="GVAlumnGroup"
                        runat="server"
                        CssClass="table table-hover table-striped"
                        DataKeyNames="alu_gru_id"
                        AutoGenerateColumns="False"
                        OnRowDeleting="GVAlumnGroup_RowDeleting"
                        OnSelectedIndexChanged="GVAlumnGroup_SelectedIndexChanged"
                        OnRowDataBound="GVAlumnGroup_RowDataBound">

                        <Columns>

                            <asp:BoundField DataField="alu_gru_id" HeaderText="ID" />
                            <asp:BoundField DataField="descripcion" HeaderText="DESCRIPCIÓN" />
                            <asp:BoundField DataField="estado" HeaderText="ESTADO" />
                            <asp:BoundField DataField="tbl_grupo_gru_id" HeaderText="FK GRUPO" />
                            <asp:BoundField DataField="gru_nombre" HeaderText="GRUPO" />
                            <asp:BoundField DataField="tbl_alumno_alu_id" HeaderText="FK ALUMNO" />
                            <asp:BoundField DataField="des" HeaderText="NOMBRE ALUMNO" />

                            <asp:CommandField ShowSelectButton="True" />
                            <asp:CommandField ShowDeleteButton="True" ItemStyle-ForeColor="Red" />

                        </Columns>

                    </asp:GridView>

                </div>

            </div>

        </div>

    </section>

</asp:Content>
