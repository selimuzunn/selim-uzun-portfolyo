<%@ Page Title="Deneyim / Eğitim" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="ExperienceEdit.aspx.cs" Inherits="SelimYasinUzun.UI.Admin.AdminExperienceEditPage" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="card border-0 shadow-sm" style="max-width: 620px;">
        <div class="card-body p-4">
            <asp:HiddenField ID="hdnId" runat="server" Value="0" />

            <asp:Panel ID="pnlError" runat="server" Visible="false" CssClass="alert alert-danger small">
                <asp:Literal ID="litErrors" runat="server" />
            </asp:Panel>

            <div class="mb-3">
                <label class="form-label" for="txtCompany">Kurum / Okul</label>
                <asp:TextBox ID="txtCompany" runat="server" CssClass="form-control" />
            </div>
            <div class="mb-3">
                <label class="form-label" for="txtPosition">Pozisyon / Bölüm</label>
                <asp:TextBox ID="txtPosition" runat="server" CssClass="form-control" />
            </div>
            <div class="row g-3 mb-3">
                <div class="col-md-6">
                    <label class="form-label" for="txtStartDate">Başlangıç Tarihi</label>
                    <asp:TextBox ID="txtStartDate" runat="server" CssClass="form-control" placeholder="Örn: Eylül 2024" />
                </div>
                <div class="col-md-6">
                    <label class="form-label" for="txtEndDate">Bitiş Tarihi</label>
                    <asp:TextBox ID="txtEndDate" runat="server" CssClass="form-control" placeholder="Örn: Devam Ediyor" />
                </div>
            </div>
            <div class="mb-3">
                <label class="form-label" for="txtDescription">Açıklama</label>
                <asp:TextBox ID="txtDescription" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3" />
            </div>
            <div class="form-check mb-3">
                <asp:CheckBox ID="chkIsEducation" runat="server" CssClass="form-check-input" />
                <label class="form-check-label" for="chkIsEducation">Bu kayıt bir Eğitim bilgisidir</label>
            </div>

            <asp:Button ID="btnSave" runat="server" Text="Kaydet" CssClass="btn btn-primary" OnClick="btnSave_Click" />
            <a href="<%= ResolveUrl("~/Admin/Experiences.aspx") %>" class="btn btn-secondary">İptal</a>
        </div>
    </div>
</asp:Content>
