<%@ Page Title="Kategori" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="CategoryEdit.aspx.cs" Inherits="SelimYasinUzun.UI.Admin.AdminCategoryEditPage" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="card border-0 shadow-sm" style="max-width: 500px;">
        <div class="card-body p-4">
            <asp:HiddenField ID="hdnId" runat="server" Value="0" />

            <asp:Panel ID="pnlError" runat="server" Visible="false" CssClass="alert alert-danger small">
                <asp:Literal ID="litErrors" runat="server" />
            </asp:Panel>

            <div class="mb-3">
                <label class="form-label" for="txtName">Kategori Adı</label>
                <asp:TextBox ID="txtName" runat="server" CssClass="form-control" />
            </div>

            <asp:Button ID="btnSave" runat="server" Text="Kaydet" CssClass="btn btn-primary" OnClick="btnSave_Click" />
            <a href="<%= ResolveUrl("~/Admin/Categories.aspx") %>" class="btn btn-secondary">İptal</a>
        </div>
    </div>
</asp:Content>
