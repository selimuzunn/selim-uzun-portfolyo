<%@ Page Title="Yetenek" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="SkillEdit.aspx.cs" Inherits="SelimYasinUzun.UI.Admin.AdminSkillEditPage" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="card border-0 shadow-sm" style="max-width: 520px;">
        <div class="card-body p-4">
            <asp:HiddenField ID="hdnId" runat="server" Value="0" />

            <asp:Panel ID="pnlError" runat="server" Visible="false" CssClass="alert alert-danger small">
                <asp:Literal ID="litErrors" runat="server" />
            </asp:Panel>

            <div class="mb-3">
                <label class="form-label" for="txtName">Yetenek Adı</label>
                <asp:TextBox ID="txtName" runat="server" CssClass="form-control" placeholder="Örn: C# & ASP.NET Web Forms" />
            </div>
            <div class="mb-3">
                <label class="form-label" for="txtCategory">Yetenek Grubu</label>
                <asp:TextBox ID="txtCategory" runat="server" CssClass="form-control" placeholder="Backend / Frontend / Veritabanı" />
            </div>
            <div class="mb-3">
                <label class="form-label" for="txtLevel">Seviye (0 - 100)</label>
                <asp:TextBox ID="txtLevel" runat="server" CssClass="form-control" TextMode="Number" Text="80" />
            </div>

            <asp:Button ID="btnSave" runat="server" Text="Kaydet" CssClass="btn btn-primary" OnClick="btnSave_Click" />
            <a href="<%= ResolveUrl("~/Admin/Skills.aspx") %>" class="btn btn-secondary">İptal</a>
        </div>
    </div>
</asp:Content>
