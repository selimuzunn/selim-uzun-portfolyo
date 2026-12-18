<%@ Page Title="Proje" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="ProjectEdit.aspx.cs" Inherits="SelimYasinUzun.UI.Admin.AdminProjectEditPage" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="card border-0 shadow-sm" style="max-width: 720px;">
        <div class="card-body p-4">
            <asp:HiddenField ID="hdnId" runat="server" Value="0" />

            <asp:Panel ID="pnlError" runat="server" Visible="false" CssClass="alert alert-danger small">
                <asp:Literal ID="litErrors" runat="server" />
            </asp:Panel>

            <div class="mb-3">
                <label class="form-label" for="txtTitle">Proje Başlığı</label>
                <asp:TextBox ID="txtTitle" runat="server" CssClass="form-control" />
            </div>
            <div class="mb-3">
                <label class="form-label" for="ddlCategory">Kategori</label>
                <asp:DropDownList ID="ddlCategory" runat="server" CssClass="form-select" />
            </div>
            <div class="mb-3">
                <label class="form-label" for="txtDescription">Açıklama</label>
                <asp:TextBox ID="txtDescription" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="4" />
            </div>
            <div class="mb-3">
                <label class="form-label" for="txtTechnologies">Kullanılan Teknolojiler (Virgülle ayırın)</label>
                <asp:TextBox ID="txtTechnologies" runat="server" CssClass="form-control" placeholder="C#, ASP.NET Web Forms, MSSQL" />
            </div>
            <div class="mb-3">
                <label class="form-label" for="txtImageUrl">Görsel URL</label>
                <asp:TextBox ID="txtImageUrl" runat="server" CssClass="form-control" placeholder="/images/project-portfolio.svg" />
            </div>
            <div class="mb-3">
                <label class="form-label" for="txtGithubUrl">GitHub URL</label>
                <asp:TextBox ID="txtGithubUrl" runat="server" CssClass="form-control" placeholder="https://github.com/selimyasinuzun/..." />
            </div>

            <asp:Button ID="btnSave" runat="server" Text="Kaydet" CssClass="btn btn-primary" OnClick="btnSave_Click" />
            <a href="<%= ResolveUrl("~/Admin/Projects.aspx") %>" class="btn btn-secondary">İptal</a>
        </div>
    </div>
</asp:Content>
