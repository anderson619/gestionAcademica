<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="Presentation.Default" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Login</title>

    <link href="resources/css/bootstrap.min.css" rel="stylesheet" />

    <style>
        body {
            background: #f4f6f9;
        }
    </style>

</head>

<body>

    <form id="form1" runat="server">

        <div class="container vh-100 d-flex justify-content-center align-items-center">

            <div class="card shadow p-4" style="width: 400px">

                <div class="text-center mb-3">

                    <img src="resources/img/logos/logo_uni.png" width="120" />

                    <h4 class="mt-2">Iniciar Sesión</h4>

                </div>

                <div class="mb-3">
                    <asp:Label ID="Label1" runat="server" Text="Correo" CssClass="form-label"></asp:Label>

                    <asp:TextBox
                        ID="TBCorreo"
                        runat="server"
                        CssClass="form-control"
                        placeholder="Ingrese su correo">
                    </asp:TextBox>
                </div>

                <div class="mb-3">

                    <asp:Label ID="Label3" runat="server" Text="Contraseña" CssClass="form-label"></asp:Label>

                    <asp:TextBox
                        ID="TBContrasena"
                        runat="server"
                        CssClass="form-control"
                        TextMode="Password"
                        placeholder="Ingrese su contraseña">
                    </asp:TextBox>

                </div>

                <div class="d-grid">

                    <asp:Button
                        ID="BtGuardar"
                        runat="server"
                        Text="Iniciar sesión"
                        CssClass="btn btn-primary"
                        OnClick="BtGuardar_Click" />

                </div>

                <div class="text-center mt-3">

                    <asp:Label ID="LblMsg" runat="server" CssClass="text-danger"></asp:Label>

                </div>

            </div>

        </div>

    </form>

</body>
</html>
