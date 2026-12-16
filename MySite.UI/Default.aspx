<%@ Page Title="Ana Sayfa" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="MySite.UI.DefaultPage" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <section class="hero-banner mb-5">
        <div class="row align-items-center g-4">
            <div class="col-lg-8">
                <p class="hero-subtitle mb-2"><asp:Literal ID="litHeroTitle" runat="server" /></p>
                <h1 class="display-6 fw-bold mb-3"><asp:Literal ID="litHeroFullName" runat="server" /></h1>
                <p class="hero-desc mb-4"><asp:Literal ID="litHeroDescription" runat="server" /></p>
                <div class="d-flex flex-wrap gap-2">
                    <a href="<%= ResolveUrl("~/Projects.aspx") %>" class="btn btn-light text-dark fw-semibold px-4">Projelerimi Gör</a>
                    <a href="<%= ResolveUrl("~/Contact.aspx") %>" class="btn btn-outline-light px-4">İletişime Geç</a>
                </div>
            </div>
            <div class="col-lg-4 text-lg-end text-center">
                <asp:Image ID="imgHeroAvatar" runat="server" CssClass="hero-avatar" />
            </div>
        </div>
    </section>

    <section class="mb-5">
        <div class="d-flex justify-content-between align-items-center mb-3">
            <div>
                <h3 class="section-heading h4 mb-1">Öne Çıkan Projeler</h3>
                <p class="text-muted small mb-0">Son geliştirilen web ve otomasyon çalışmaları</p>
            </div>
            <a href="<%= ResolveUrl("~/Projects.aspx") %>" class="btn btn-sm btn-outline-navy">Tümünü Gör</a>
        </div>

        <div class="row g-4">
            <asp:Repeater ID="rptProjects" runat="server">
                <ItemTemplate>
                    <div class="col-md-4">
                        <div class="card site-card project-card h-100">
                            <img src='<%# GetProjectThumb(Eval("ImageUrl")) %>' alt='<%# HtmlEncode(Eval("Title")) %>' class="project-thumb" />
                            <div class="card-body d-flex flex-column p-4">
                                <div class="mb-2">
                                    <span class="badge-navy-soft"><%# HtmlEncode(Eval("CategoryName")) %></span>
                                </div>
                                <h5 class="fw-bold mb-2" style="color: var(--navy-900);"><%# HtmlEncode(Eval("Title")) %></h5>
                                <p class="text-muted small mb-3 flex-grow-1"><%# HtmlEncode(Eval("Description")) %></p>

                                <%# RenderTechTags(Eval("Technologies"), 4) %>

                                <%# RenderGithubButton(Eval("GithubUrl"), "GitHub'da İncele") %>
                            </div>
                        </div>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>
    </section>

    <section class="row g-4">
        <div class="col-lg-6">
            <div class="card site-card h-100 p-4">
                <div class="d-flex justify-content-between align-items-center mb-3">
                    <h4 class="section-heading h5 mb-0">Temel Yetenekler</h4>
                    <a href="<%= ResolveUrl("~/Skills.aspx") %>" class="text-decoration-none small fw-semibold" style="color: var(--navy-700);">Tümü &rarr;</a>
                </div>
                <asp:Repeater ID="rptSkills" runat="server">
                    <ItemTemplate>
                        <div class="mb-3">
                            <div class="d-flex justify-content-between small mb-1">
                                <span class="fw-semibold"><%# HtmlEncode(Eval("Name")) %></span>
                                <span class="text-muted">%<%# Eval("Level") %></span>
                            </div>
                            <div class="progress progress-navy" style="height: 8px;">
                                <div class="progress-bar" style='width: <%# Eval("Level") %>%;'></div>
                            </div>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
        </div>

        <div class="col-lg-6">
            <div class="card site-card h-100 p-4">
                <div class="d-flex justify-content-between align-items-center mb-3">
                    <h4 class="section-heading h5 mb-0">Eğitim ve Deneyim</h4>
                    <a href="<%= ResolveUrl("~/About.aspx") %>" class="text-decoration-none small fw-semibold" style="color: var(--navy-700);">Detaylar &rarr;</a>
                </div>
                <div class="d-flex flex-column gap-3">
                    <asp:Repeater ID="rptExperiences" runat="server">
                        <ItemTemplate>
                            <div class="p-3 rounded-2" style="background-color: var(--surface-bg); border-left: 3px solid var(--navy-800);">
                                <div class="d-flex justify-content-between align-items-start gap-2">
                                    <strong class="small" style="color: var(--navy-900);"><%# HtmlEncode(Eval("Position")) %></strong>
                                    <span class="badge-navy-soft"><%# (bool)Eval("IsEducation") ? "Eğitim" : "Deneyim" %></span>
                                </div>
                                <div class="small text-muted mt-1"><%# HtmlEncode(Eval("Company")) %> · <%# HtmlEncode(Eval("StartDate")) %> - <%# HtmlEncode(Eval("EndDate")) %></div>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>
            </div>
        </div>
    </section>
</asp:Content>
