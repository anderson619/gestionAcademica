<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="WFSubject.aspx.cs" Inherits="Presentation.WFSubject" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <section class="container py-4">

        <div class="card shadow">

            <div class="card-header bg-primary text-white">
                <h4 class="mb-0">Gestión de Asignaturas</h4>
            </div>

            <div class="card-body">

                <div class="row g-3">

                    <!-- COLUMNA 1 -->
                    <div class="col-md-4">

                        <asp:Label ID="Label1" runat="server" Text="Asignatura"></asp:Label>
                        <asp:TextBox ID="TBId" runat="server" CssClass="form-control"></asp:TextBox>

                        <asp:Label ID="Label2" runat="server" Text="Código" CssClass="mt-2"></asp:Label>
                        <asp:TextBox ID="TBCodigo" runat="server" CssClass="form-control"></asp:TextBox>

                        <asp:Label ID="Label3" runat="server" Text="Nombre" CssClass="mt-2"></asp:Label>
                        <asp:TextBox ID="TBNombre" runat="server" CssClass="form-control"></asp:TextBox>

                    </div>

                    <!-- COLUMNA 2 -->
                    <div class="col-md-4">

                        <asp:Label ID="Label4" runat="server" Text="Número de créditos"></asp:Label>
                        <asp:TextBox ID="TBCreditos" runat="server" CssClass="form-control"></asp:TextBox>

                        <asp:Label ID="Label5" runat="server" Text="Seleccione grupo" CssClass="mt-2"></asp:Label>
                        <asp:DropDownList ID="DDLgrupo" runat="server" CssClass="form-select"></asp:DropDownList>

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
                <h5 class="mb-0">Lista de Asignaturas</h5>
            </div>

            <div class="card-body">

                <div class="table-responsive">

                    <asp:GridView ID="GVSubject"
                        runat="server"
                        CssClass="table table-hover table-striped"
                        DataKeyNames="asi_id"
                        AutoGenerateColumns="False"
                        OnRowDeleting="GVSubject_RowDeleting"
                        OnSelectedIndexChanged="GVSubject_SelectedIndexChanged"
                        OnRowDataBound="GVSubject_RowDataBound">

                        <Columns>

                            <asp:BoundField DataField="asi_id" HeaderText="ID" />
                            <asp:BoundField DataField="asi_codigo" HeaderText="CÓDIGO" />
                            <asp:BoundField DataField="asi_nombre" HeaderText="NOMBRE" />
                            <asp:BoundField DataField="asi_num_creditos" HeaderText="CRÉDITOS" />
                            <asp:BoundField DataField="tbl_grupo_gru_id" HeaderText="FK GRUPO" />
                            <asp:BoundField DataField="gru_nombre" HeaderText="GRUPO" />

                            <asp:CommandField ShowSelectButton="True" />
                            <asp:CommandField ShowDeleteButton="True" ItemStyle-ForeColor="Red" />

                        </Columns>

                    </asp:GridView>

                </div>

            </div>

        </div>

    </section>

</asp:Content>
