<%@ Page Title="Hata" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Error.aspx.cs" Inherits="SelimYasinUzun.UI.ErrorPage" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="card site-card p-5 text-center">
        <h2 class="section-heading text-danger mb-2">Bir Hata Oluştu</h2>
        <p class="text-muted mb-4">İsteğiniz işlenirken beklenmeyen bir hata meydana geldi. Lütfen daha sonra tekrar deneyin.</p>
        <div>
            <a href="<%= ResolveUrl("~/Default.aspx") %>" class="btn btn-navy px-4">Ana Sayfaya Dön</a>
        </div>
    </div>
</asp:Content>
