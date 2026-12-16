<%@ Page Title="İletişim" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Contact.aspx.cs" Inherits="MySite.UI.ContactPage" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="mb-4">
        <h2 class="section-heading mb-1">İletişim</h2>
        <p class="text-muted mb-0">Projeler, iş birlikleri veya sorularınız için mesaj bırakabilirsiniz</p>
    </div>

    <div class="row g-4">
        <div class="col-lg-4">
            <div class="contact-navy-panel p-4 h-100">
                <h5 class="fw-bold mb-4">İletişim Bilgileri</h5>

                <div class="mb-3">
                    <span class="text-label">Ad Soyad</span>
                    <span><asp:Literal ID="litFullName" runat="server" /></span>
                </div>
                <div class="mb-3">
                    <span class="text-label">E-posta</span>
                    <span><asp:Literal ID="litEmail" runat="server" /></span>
                </div>
                <div class="mb-3">
                    <span class="text-label">Telefon</span>
                    <span><asp:Literal ID="litPhone" runat="server" /></span>
                </div>
                <div class="mb-0">
                    <span class="text-label">Konum</span>
                    <span><asp:Literal ID="litLocation" runat="server" /></span>
                </div>
            </div>
        </div>

        <div class="col-lg-8">
            <div class="card site-card p-4">
                <h5 class="section-heading mb-3">Mesaj Gönder</h5>

                <asp:Panel ID="pnlSuccess" runat="server" Visible="false" CssClass="alert alert-success">
                    Mesajınız başarıyla gönderildi.
                </asp:Panel>

                <asp:Panel ID="pnlError" runat="server" Visible="false" CssClass="alert alert-danger small">
                    <asp:Literal ID="litErrors" runat="server" />
                </asp:Panel>

                <div class="row g-3">
                    <div class="col-md-6">
                        <label class="form-label small fw-semibold" for="txtName">Adınız Soyadınız</label>
                        <asp:TextBox ID="txtName" runat="server" CssClass="form-control" />
                    </div>
                    <div class="col-md-6">
                        <label class="form-label small fw-semibold" for="txtEmail">E-posta</label>
                        <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" TextMode="Email" />
                    </div>
                    <div class="col-12">
                        <label class="form-label small fw-semibold" for="txtSubject">Konu</label>
                        <asp:TextBox ID="txtSubject" runat="server" CssClass="form-control" />
                    </div>
                    <div class="col-12">
                        <label class="form-label small fw-semibold" for="txtContent">Mesajınız</label>
                        <asp:TextBox ID="txtContent" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="4" />
                    </div>
                </div>

                <asp:Button ID="btnSend" runat="server" Text="Mesajı Gönder" CssClass="btn btn-navy mt-3 px-4" OnClick="btnSend_Click" />
            </div>
        </div>
    </div>
</asp:Content>
