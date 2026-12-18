<%@ Page Title="Mesaj Detayı" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="MessageDetail.aspx.cs" Inherits="SelimYasinUzun.UI.Admin.AdminMessageDetailPage" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="card border-0 shadow-sm" style="max-width: 720px;">
        <div class="card-header bg-white d-flex justify-content-between align-items-center">
            <h6 class="fw-bold mb-0"><asp:Literal ID="litSubject" runat="server" /></h6>
            <span class="small text-muted"><asp:Literal ID="litDate" runat="server" /></span>
        </div>
        <div class="card-body p-4">
            <div class="mb-3">
                <strong>Gönderen:</strong> <asp:Literal ID="litName" runat="server" /> (<asp:HyperLink ID="lnkEmail" runat="server" />)
            </div>
            <hr />
            <p class="lh-lg mb-4"><asp:Literal ID="litContent" runat="server" /></p>
            <a href="<%= ResolveUrl("~/Admin/Messages.aspx") %>" class="btn btn-secondary btn-sm">Mesajlara Dön</a>
        </div>
    </div>
</asp:Content>
