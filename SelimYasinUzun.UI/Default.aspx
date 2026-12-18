<%@ Page Title="Ana Sayfa" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="SelimYasinUzun.UI.DefaultPage" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <section class="hero-banner mb-4">
        <div class="row align-items-center g-4">
            <div class="col-lg-8">
                <div class="hero-status-pill mb-3">
                    <span class="hero-status-dot"></span>
                    <span>Yeni projelere ve yazılım iş birliklerine açık</span>
                </div>
                <p class="hero-subtitle mb-2"><asp:Literal ID="litHeroTitle" runat="server" /></p>
                <h1 class="hero-title mb-3"><asp:Literal ID="litHeroFullName" runat="server" /></h1>
                <p class="hero-desc mb-4"><asp:Literal ID="litHeroDescription" runat="server" /></p>
                <div class="d-flex flex-wrap gap-3">
                    <a href="<%= ResolveUrl("~/Projects.aspx") %>" class="btn btn-hero-primary">Projelerimi İncele &rarr;</a>
                    <a href="<%= ResolveUrl("~/Contact.aspx") %>" class="btn btn-hero-secondary">İletişime Geç</a>
                </div>
            </div>
            <div class="col-lg-4 text-center text-lg-end">
                <div class="hero-avatar-frame">
                    <asp:Image ID="imgHeroAvatar" runat="server" CssClass="hero-avatar" />
                    <div class="hero-avatar-caption font-mono-tech">Clean Architecture · .NET &amp; MSSQL</div>
                </div>
            </div>
        </div>
    </section>

    <section class="kpi-strip mb-5">
        <div class="row g-3">
            <div class="col-6 col-lg-3">
                <div class="kpi-card">
                    <div class="kpi-value">5 Katman</div>
                    <div class="kpi-label">Clean Architecture Mimarisi</div>
                </div>
            </div>
            <div class="col-6 col-lg-3">
                <div class="kpi-card">
                    <div class="kpi-value">4+ Proje</div>
                    <div class="kpi-label">Web, Otomasyon &amp; CMS</div>
                </div>
            </div>
            <div class="col-6 col-lg-3">
                <div class="kpi-card">
                    <div class="kpi-value">EF6 &amp; MSSQL</div>
                    <div class="kpi-label">Code-First &amp; Generic Repo</div>
                </div>
            </div>
            <div class="col-6 col-lg-3">
                <div class="kpi-card">
                    <div class="kpi-value">Dinamik CMS</div>
                    <div class="kpi-label">Tam Kontrollü Yönetim Paneli</div>
                </div>
            </div>
        </div>
    </section>

    <section class="mb-5">
        <div class="d-flex flex-column flex-sm-row justify-content-between align-items-sm-end mb-4 gap-2">
            <div>
                <span class="section-eyebrow">SEÇİLMİŞ ÇALIŞMALAR</span>
                <h2 class="section-heading h3 mb-1">Öne Çıkan Projeler</h2>
                <p class="text-muted small mb-0">Katmanlı mimari, veritabanı tasarımı ve modern arayüzlerle geliştirilen çalışmalar</p>
            </div>
            <a href="<%= ResolveUrl("~/Projects.aspx") %>" class="btn btn-sm btn-outline-navy px-3">Tüm Projeleri Gör &rarr;</a>
        </div>

        <div class="row g-4">
            <asp:Repeater ID="rptProjects" runat="server">
                <ItemTemplate>
                    <div class="col-md-4">
                        <div class="card site-card project-card h-100">
                            <div class="project-thumb-wrap">
                                <img src='<%# GetProjectThumb(Eval("ImageUrl")) %>' alt='<%# HtmlEncode(Eval("Title")) %>' class="project-thumb" />
                            </div>
                            <div class="card-body d-flex flex-column p-4">
                                <div class="mb-2">
                                    <span class="badge-navy-soft"><%# HtmlEncode(Eval("CategoryName")) %></span>
                                </div>
                                <h5 class="fw-bold mb-2" style="color: var(--navy-900); line-height: 1.35;"><%# HtmlEncode(Eval("Title")) %></h5>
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
                <div class="d-flex justify-content-between align-items-center mb-4">
                    <div>
                        <span class="section-eyebrow">TEKNOLOJİ YIĞINI</span>
                        <h3 class="section-heading h5 mb-0">Temel Yetenekler</h3>
                    </div>
                    <a href="<%= ResolveUrl("~/Skills.aspx") %>" class="text-decoration-none small fw-semibold" style="color: var(--accent-blue);">Tümü &rarr;</a>
                </div>
                <asp:Repeater ID="rptSkills" runat="server">
                    <ItemTemplate>
                        <div class="mb-3">
                            <div class="d-flex justify-content-between align-items-center small mb-1">
                                <span class="fw-semibold" style="color: var(--navy-900);"><%# HtmlEncode(Eval("Name")) %></span>
                                <span class="font-mono-tech fw-semibold" style="color: var(--accent-blue);">%<%# Eval("Level") %></span>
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
                <div class="d-flex justify-content-between align-items-center mb-4">
                    <div>
                        <span class="section-eyebrow">KARİYER YOLCULUĞU</span>
                        <h3 class="section-heading h5 mb-0">Eğitim ve Deneyim</h3>
                    </div>
                    <a href="<%= ResolveUrl("~/About.aspx") %>" class="text-decoration-none small fw-semibold" style="color: var(--accent-blue);">Detaylar &rarr;</a>
                </div>
                <div class="timeline-list d-flex flex-column gap-3">
                    <asp:Repeater ID="rptExperiences" runat="server">
                        <ItemTemplate>
                            <div class="timeline-item">
                                <div class="d-flex justify-content-between align-items-start gap-2">
                                    <strong class="small" style="color: var(--navy-900);"><%# HtmlEncode(Eval("Position")) %></strong>
                                    <span class="badge-navy-soft"><%# (bool)Eval("IsEducation") ? "Eğitim" : "Deneyim" %></span>
                                </div>
                                <div class="small text-muted mt-1"><%# HtmlEncode(Eval("Company")) %> &middot; <%# HtmlEncode(Eval("StartDate")) %> - <%# HtmlEncode(Eval("EndDate")) %></div>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
                </div>
            </div>
        </div>
    </section>
</asp:Content>
