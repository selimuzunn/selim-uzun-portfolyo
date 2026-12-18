<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="SelimYasinUzun.UI.Admin.LoginPage" %>
<!DOCTYPE html>
<html lang="tr">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Admin Girişi - selimyasinuzun.com</title>
    <link rel="icon" href="<%= ResolveUrl("~/favicon.ico") %>" />
    <link rel="stylesheet" href="<%= ResolveUrl("~/lib/bootstrap/dist/css/bootstrap.min.css") %>" />
</head>
<body style="background-color: #F3F6FA;">
    <form id="form1" runat="server">
        <div class="container py-5">
            <div class="row justify-content-center">
                <div class="col-md-4">
                    <div class="card shadow-sm" style="border: 1px solid #DCE4EE; border-radius: 10px;">
                        <div class="card-body p-4">
                            <h4 class="text-center fw-bold mb-3" style="color: #0B1D39;">Yönetim Paneli Girişi</h4>

                            <asp:Panel ID="pnlError" runat="server" Visible="false" CssClass="alert alert-danger py-2 small">
                                <asp:Literal ID="litError" runat="server" />
                            </asp:Panel>

                            <div class="mb-3">
                                <label class="form-label small fw-semibold" for="txtUserName">Kullanıcı Adı</label>
                                <asp:TextBox ID="txtUserName" runat="server" CssClass="form-control" placeholder="admin" />
                            </div>
                            <div class="mb-3">
                                <label class="form-label small fw-semibold" for="txtPassword">Şifre</label>
                                <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control" TextMode="Password" />
                            </div>
                            <asp:Button ID="btnLogin" runat="server" Text="Giriş Yap" CssClass="btn w-100 text-white fw-semibold" style="background-color: #0B1D39;" OnClick="btnLogin_Click" />

                            <hr />
                            <div class="text-center small text-muted mb-2">
                                Kullanıcı: <code>admin</code> / Şifre: <code>Selim2026!</code>
                            </div>
                            <div class="text-center">
                                <a href="<%= ResolveUrl("~/Default.aspx") %>" class="small">Portfolyo Sitesine Dön</a>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </form>
</body>
</html>
