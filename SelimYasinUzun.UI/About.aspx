<%@ Page Title="Hakkımda" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="About.aspx.cs" Inherits="SelimYasinUzun.UI.AboutPage" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="card site-card p-4 p-md-5 mb-5">
        <div class="row align-items-center g-4">
            <div class="col-md-3 text-center">
                <asp:Image ID="imgAvatar" runat="server" CssClass="about-avatar" />
            </div>
            <div class="col-md-9">
                <span class="badge-navy-soft mb-2 d-inline-block"><asp:Literal ID="litTitle" runat="server" /></span>
                <h1 class="section-heading h2 mb-3"><asp:Literal ID="litFullName" runat="server" /></h1>
                <p class="text-muted mb-4"><asp:Literal ID="litDescription" runat="server" /></p>

                <div class="row g-3 small mb-4">
                    <div class="col-sm-4">
                        <div class="p-2 px-3 rounded-3" style="background: var(--surface-bg); border: 1px solid var(--card-border);">
                            <div class="text-muted" style="font-size: 0.72rem; text-transform: uppercase;">E-posta</div>
                            <strong style="color: var(--navy-900);"><asp:Literal ID="litEmail" runat="server" /></strong>
                        </div>
                    </div>
                    <div class="col-sm-4">
                        <div class="p-2 px-3 rounded-3" style="background: var(--surface-bg); border: 1px solid var(--card-border);">
                            <div class="text-muted" style="font-size: 0.72rem; text-transform: uppercase;">Telefon</div>
                            <strong style="color: var(--navy-900);"><asp:Literal ID="litPhone" runat="server" /></strong>
                        </div>
                    </div>
                    <div class="col-sm-4">
                        <div class="p-2 px-3 rounded-3" style="background: var(--surface-bg); border: 1px solid var(--card-border);">
                            <div class="text-muted" style="font-size: 0.72rem; text-transform: uppercase;">Konum</div>
                            <strong style="color: var(--navy-900);"><asp:Literal ID="litLocation" runat="server" /></strong>
                        </div>
                    </div>
                </div>

                <div class="d-flex flex-wrap gap-2">
                    <asp:HyperLink ID="lnkGithub" runat="server" Target="_blank" CssClass="btn btn-sm btn-navy px-4 py-2" Text="GitHub Profilim" Visible="false" />
                    <asp:HyperLink ID="lnkLinkedIn" runat="server" Target="_blank" CssClass="btn btn-sm btn-outline-navy px-4 py-2" Text="LinkedIn" Visible="false" />
                </div>
            </div>
        </div>
    </div>

    <div class="mb-3">
        <span class="section-eyebrow">GEÇMİŞ</span>
        <h2 class="section-heading h4 mb-0">Eğitim ve Deneyim Geçmişi</h2>
    </div>
    <div class="card site-card p-4">
        <div class="timeline-list d-flex flex-column gap-3">
            <asp:Repeater ID="rptExperiences" runat="server">
                <ItemTemplate>
                    <div class="timeline-item">
                        <div class="d-flex flex-wrap justify-content-between align-items-start gap-2 mb-1">
                            <div>
                                <strong style="color: var(--navy-900);"><%# HtmlEncode(Eval("Position")) %></strong>
                                <div class="small fw-semibold" style="color: var(--accent-blue);"><%# HtmlEncode(Eval("Company")) %></div>
                            </div>
                            <div class="d-flex align-items-center gap-2">
                                <span class="small text-muted font-mono-tech"><%# HtmlEncode(Eval("StartDate")) %> - <%# HtmlEncode(Eval("EndDate")) %></span>
                                <span class="badge-navy-soft"><%# (bool)Eval("IsEducation") ? "Eğitim" : "Deneyim" %></span>
                            </div>
                        </div>
                        <p class="small text-muted mb-0 mt-2"><%# HtmlEncode(Eval("Description")) %></p>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>
    </div>
</asp:Content>
