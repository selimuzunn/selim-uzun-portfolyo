<%@ Page Title="Hakkımda Bilgileri" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="About.aspx.cs" Inherits="SelimYasinUzun.UI.Admin.AdminAboutPage" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="card border-0 shadow-sm">
        <div class="card-body p-4">
            <asp:HiddenField ID="hdnId" runat="server" />

            <asp:Panel ID="pnlError" runat="server" Visible="false" CssClass="alert alert-danger small">
                <asp:Literal ID="litErrors" runat="server" />
            </asp:Panel>

            <div class="row g-3">
                <div class="col-md-6">
                    <label class="form-label" for="txtFullName">Ad Soyad</label>
                    <asp:TextBox ID="txtFullName" runat="server" CssClass="form-control" />
                </div>
                <div class="col-md-6">
                    <label class="form-label" for="txtTitle">Ünvan</label>
                    <asp:TextBox ID="txtTitle" runat="server" CssClass="form-control" />
                </div>
                <div class="col-12">
                    <label class="form-label" for="txtDescription">Açıklama</label>
                    <asp:TextBox ID="txtDescription" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="4" />
                </div>
                <div class="col-md-6">
                    <label class="form-label" for="txtEmail">E-posta</label>
                    <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" />
                </div>
                <div class="col-md-6">
                    <label class="form-label" for="txtPhone">Telefon</label>
                    <asp:TextBox ID="txtPhone" runat="server" CssClass="form-control" />
                </div>
                <div class="col-md-6">
                    <label class="form-label" for="txtLocation">Konum</label>
                    <asp:TextBox ID="txtLocation" runat="server" CssClass="form-control" />
                </div>
                <div class="col-md-6">
                    <label class="form-label" for="txtImageUrl">Profil Görsel URL</label>
                    <asp:TextBox ID="txtImageUrl" runat="server" CssClass="form-control" />
                </div>
                <div class="col-md-6">
                    <label class="form-label" for="txtGithubUrl">GitHub URL</label>
                    <asp:TextBox ID="txtGithubUrl" runat="server" CssClass="form-control" />
                </div>
                <div class="col-md-6">
                    <label class="form-label" for="txtLinkedInUrl">LinkedIn URL</label>
                    <asp:TextBox ID="txtLinkedInUrl" runat="server" CssClass="form-control" />
                </div>
            </div>

            <asp:Button ID="btnSave" runat="server" Text="Değişiklikleri Kaydet" CssClass="btn btn-primary mt-4" OnClick="btnSave_Click" />
        </div>
    </div>
</asp:Content>
