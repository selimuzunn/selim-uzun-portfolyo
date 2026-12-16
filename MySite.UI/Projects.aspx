<%@ Page Title="Projeler" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Projects.aspx.cs" Inherits="MySite.UI.ProjectsPage" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="d-flex flex-column flex-md-row justify-content-between align-items-md-end mb-4 gap-3">
        <div>
            <h2 class="section-heading mb-1">Projelerim</h2>
            <p class="text-muted mb-0">Geliştirdiğim yazılım, web ve otomasyon projeleri</p>
        </div>

        <div class="d-flex flex-wrap gap-2">
            <a href="<%= ResolveUrl("~/Projects.aspx") %>"
               class="btn btn-sm <%= !SelectedCategoryId.HasValue ? "btn-navy" : "btn-outline-navy" %>">
                Tümü
            </a>
            <asp:Repeater ID="rptCategories" runat="server">
                <ItemTemplate>
                    <a href='<%# ResolveUrl("~/Projects.aspx?categoryId=" + Eval("Id")) %>'
                       class='btn btn-sm <%# SelectedCategoryId == (int)Eval("Id") ? "btn-navy" : "btn-outline-navy" %>'>
                        <%# HtmlEncode(Eval("Name")) %> (<%# Eval("ProjectCount") %>)
                    </a>
                </ItemTemplate>
            </asp:Repeater>
        </div>
    </div>

    <asp:Panel ID="pnlEmpty" runat="server" Visible="false" CssClass="card site-card p-4 text-center text-muted">
        Bu kategoride henüz proje bulunmuyor.
    </asp:Panel>

    <asp:Panel ID="pnlList" runat="server">
        <div class="row g-4">
            <asp:Repeater ID="rptProjects" runat="server">
                <ItemTemplate>
                    <div class="col-md-6 col-lg-4">
                        <div class="card site-card project-card h-100">
                            <img src='<%# GetProjectThumb(Eval("ImageUrl")) %>' alt='<%# HtmlEncode(Eval("Title")) %>' class="project-thumb" />
                            <div class="card-body d-flex flex-column p-4">
                                <div class="mb-2">
                                    <span class="badge-navy-soft"><%# HtmlEncode(Eval("CategoryName")) %></span>
                                </div>
                                <h5 class="fw-bold mb-2" style="color: var(--navy-900);"><%# HtmlEncode(Eval("Title")) %></h5>
                                <p class="text-muted small mb-3 flex-grow-1"><%# HtmlEncode(Eval("Description")) %></p>

                                <%# RenderTechTags(Eval("Technologies")) %>

                                <%# RenderGithubButton(Eval("GithubUrl"), "GitHub'da Gör") %>
                            </div>
                        </div>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>
    </asp:Panel>
</asp:Content>
