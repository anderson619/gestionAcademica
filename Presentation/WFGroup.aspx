<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="WFGroup.aspx.cs" Inherits="Presentation.WFGroupaspx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <section>
        <div class="container-fluid">
            <div class="row">
                <div class="col">
                    <asp:Label ID="Label1" runat="server" Text="Categoria"></asp:Label>
                    <asp:TextBox ID="TBId" runat="server" CssClass="form-control"></asp:TextBox><br />

                    <asp:Label ID="Label3" runat="server" Text="Nombre: "></asp:Label>
                    <asp:TextBox ID="TBNombre" runat="server" CssClass="form-control"></asp:TextBox><br />

                    <asp:Label ID="Label4" runat="server" Text="Numero de cupo: "></asp:Label>
                    <asp:TextBox ID="TBCupo" runat="server" CssClass="form-control"></asp:TextBox>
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
                    <asp:GridView ID="GVGrupo" runat="server" class="table table-hover" DataKeyNames="gru_id" OnRowDeleting="GVGrupo_RowDeleting" OnSelectedIndexChanged="GVGrupo_SelectedIndexChanged" AutoGenerateColumns="False" OnRowDataBound="GVGrupo_RowDataBound">
                        <Columns>
                            <asp:BoundField DataField="gru_id" HeaderText="ID" />
                            <asp:BoundField DataField="gru_nombre" HeaderText="GRUPO" />
                            <asp:BoundField DataField="gru_cupo" HeaderText="CANTIDAD" />

                            <asp:CommandField ShowSelectButton="True" />
                            <asp:CommandField ShowDeleteButton="True" ItemStyle-ForeColor="Red" />
                        </Columns>
                    </asp:GridView>
                </div>
            </div>
        </div>
    </section>
</asp:Content>
