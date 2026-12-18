<%@ Page Title="İletişim" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Contact.aspx.cs" Inherits="SelimYasinUzun.UI.ContactPage" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="page-header-banner">
        <span class="section-eyebrow" style="color: #38BDF8;">BAĞLANTI KURUN</span>
        <h1 class="h2 fw-bold mb-1">İletişim</h1>
        <p class="small mb-0">Projeler, iş birlikleri veya yazılım danışmanlığı için doğrudan mesaj bırakabilirsiniz</p>
    </div>

    <div class="row g-4">
        <div class="col-lg-4">
            <div class="contact-navy-panel p-4 h-100 d-flex flex-column gap-3">
                <h5 class="fw-bold mb-1">İletişim Bilgileri</h5>

                <div class="contact-info-row">
                    <span class="text-label">Ad Soyad</span>
                    <span class="fw-semibold"><asp:Literal ID="litFullName" runat="server" /></span>
                </div>
                <div class="contact-info-row">
                    <span class="text-label">E-posta</span>
                    <span class="fw-semibold"><asp:Literal ID="litEmail" runat="server" /></span>
                </div>
                <div class="contact-info-row">
                    <span class="text-label">Telefon</span>
                    <span class="fw-semibold"><asp:Literal ID="litPhone" runat="server" /></span>
                </div>
                <div class="contact-info-row">
                    <span class="text-label">Konum</span>
                    <span class="fw-semibold"><asp:Literal ID="litLocation" runat="server" /></span>
                </div>
            </div>
        </div>

        <div class="col-lg-8">
            <div class="card site-card p-4 p-md-5">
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
                        <asp:TextBox ID="txtName" runat="server" CssClass="form-control" placeholder="Örn. Ahmet Yılmaz" />
                    </div>
                    <div class="col-md-6">
                        <label class="form-label small fw-semibold" for="txtEmail">E-posta</label>
                        <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" TextMode="Email" placeholder="ornek@mail.com" />
                    </div>
                    <div class="col-12">
                        <label class="form-label small fw-semibold" for="txtSubject">Konu</label>
                        <asp:TextBox ID="txtSubject" runat="server" CssClass="form-control" placeholder="Proje / İş Birliği Konusu" />
                    </div>
                    <div class="col-12">
                        <label class="form-label small fw-semibold" for="txtContent">Mesajınız</label>
                        <asp:TextBox ID="txtContent" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="4" placeholder="Mesajınızı buraya yazın..." />
                    </div>
                </div>

                <asp:Button ID="btnSend" runat="server" Text="Mesajı Gönder" CssClass="btn btn-navy mt-4 px-4 py-2" OnClick="btnSend_Click" />
            </div>
        </div>
    </div>
</asp:Content>
