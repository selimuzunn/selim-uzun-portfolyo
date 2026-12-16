<%@ Page Title="Yetenekler" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Skills.aspx.cs" Inherits="MySite.UI.SkillsPage" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="mb-4">
        <h2 class="section-heading mb-1">Teknik Yetenekler</h2>
        <p class="text-muted mb-0">Kullanılan programlama dilleri, çatılar ve veritabanı teknolojileri</p>
    </div>

    <div class="row g-4">
        <asp:Repeater ID="rptSkills" runat="server">
            <ItemTemplate>
                <div class="col-md-6">
                    <div class="card site-card p-4 h-100">
                        <div class="d-flex justify-content-between align-items-center mb-2">
                            <div>
                                <h6 class="fw-bold mb-0" style="color: var(--navy-900);"><%# HtmlEncode(Eval("Name")) %></h6>
                                <span class="small text-muted"><%# HtmlEncode(Eval("Category")) %></span>
                            </div>
                            <span class="badge-navy-soft">%<%# Eval("Level") %></span>
                        </div>
                        <div class="progress progress-navy mt-2" style="height: 10px;">
                            <div class="progress-bar" style='width: <%# Eval("Level") %>%;'></div>
                        </div>
                    </div>
                </div>
            </ItemTemplate>
        </asp:Repeater>
    </div>
</asp:Content>
