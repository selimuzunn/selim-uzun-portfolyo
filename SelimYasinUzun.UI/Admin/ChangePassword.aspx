<%@ Page Title="Şifre Değiştir" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="ChangePassword.aspx.cs" Inherits="SelimYasinUzun.UI.Admin.AdminChangePasswordPage" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="card shadow-sm" style="max-width: 520px;">
        <div class="card-body p-4">
            <asp:Panel ID="pnlError" runat="server" Visible="false" CssClass="alert alert-danger small">
                <asp:Literal ID="litErrors" runat="server" />
            </asp:Panel>

            <div class="mb-3">
                <label class="form-label" for="txtCurrentPassword">Mevcut Şifre</label>
                <asp:TextBox ID="txtCurrentPassword" runat="server" CssClass="form-control" TextMode="Password" />
            </div>
            <div class="mb-3">
                <label class="form-label" for="txtNewPassword">Yeni Şifre</label>
                <asp:TextBox ID="txtNewPassword" runat="server" CssClass="form-control" TextMode="Password" />
            </div>
            <div class="mb-3">
                <label class="form-label" for="txtConfirmPassword">Yeni Şifre (Tekrar)</label>
                <asp:TextBox ID="txtConfirmPassword" runat="server" CssClass="form-control" TextMode="Password" />
            </div>

            <asp:Button ID="btnUpdate" runat="server" Text="Şifreyi Güncelle" CssClass="btn btn-primary" OnClick="btnUpdate_Click" />
        </div>
    </div>
</asp:Content>
