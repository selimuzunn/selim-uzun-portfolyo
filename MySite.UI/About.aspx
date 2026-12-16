<%@ Page Title="Hakkımda" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="About.aspx.cs" Inherits="MySite.UI.AboutPage" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="card site-card p-4 p-md-5 mb-5">
        <div class="row align-items-center g-4">
            <div class="col-md-3 text-center">
                <asp:Image ID="imgAvatar" runat="server" CssClass="img-fluid rounded-3 border" style="max-width: 190px; border-color: var(--card-border) !important;" />
            </div>
            <div class="col-md-9">
                <span class="badge-navy-soft mb-2 d-inline-block"><asp:Literal ID="litTitle" runat="server" /></span>
                <h2 class="section-heading mb-3"><asp:Literal ID="litFullName" runat="server" /></h2>
                <p class="text-muted mb-4"><asp:Literal ID="litDescription" runat="server" /></p>

                <div class="row g-2 small mb-4">
                    <div class="col-sm-4"><strong>E-posta:</strong> <asp:Literal ID="litEmail" runat="server" /></div>
                    <div class="col-sm-4"><strong>Telefon:</strong> <asp:Literal ID="litPhone" runat="server" /></div>
                    <div class="col-sm-4"><strong>Konum:</strong> <asp:Literal ID="litLocation" runat="server" /></div>
                </div>

                <div class="d-flex flex-wrap gap-2">
                    <asp:HyperLink ID="lnkGithub" runat="server" Target="_blank" CssClass="btn btn-sm btn-navy px-3" Text="GitHub" Visible="false" />
                    <asp:HyperLink ID="lnkLinkedIn" runat="server" Target="_blank" CssClass="btn btn-sm btn-outline-navy px-3" Text="LinkedIn" Visible="false" />
                </div>
            </div>
        </div>
    </div>

    <h3 class="section-heading h4 mb-3">Eğitim ve Deneyim Geçmişi</h3>
    <div class="card site-card overflow-hidden">
        <div class="table-responsive">
            <table class="table table-hover align-middle mb-0">
                <thead style="background-color: var(--navy-900); color: #FFFFFF;">
                    <tr>
                        <th class="py-3 ps-4">Kurum / Okul</th>
                        <th class="py-3">Pozisyon / Bölüm</th>
                        <th class="py-3">Tarih</th>
                        <th class="py-3 pe-4">Tür</th>
                    </tr>
                </thead>
                <tbody>
                    <asp:Repeater ID="rptExperiences" runat="server">
                        <ItemTemplate>
                            <tr>
                                <td class="ps-4 py-3">
                                    <strong style="color: var(--navy-900);"><%# HtmlEncode(Eval("Company")) %></strong>
                                    <div class="small text-muted mt-1"><%# HtmlEncode(Eval("Description")) %></div>
                                </td>
                                <td><%# HtmlEncode(Eval("Position")) %></td>
                                <td class="text-nowrap small text-muted"><%# HtmlEncode(Eval("StartDate")) %> - <%# HtmlEncode(Eval("EndDate")) %></td>
                                <td class="pe-4"><span class="badge-navy-soft"><%# (bool)Eval("IsEducation") ? "Eğitim" : "Deneyim" %></span></td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
                </tbody>
            </table>
        </div>
    </div>
</asp:Content>
