<%@ Page Title="Deneyim & Eğitim" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="Experiences.aspx.cs" Inherits="SelimYasinUzun.UI.Admin.AdminExperiencesPage" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="d-flex justify-content-end mb-3">
        <a href="<%= ResolveUrl("~/Admin/ExperienceEdit.aspx") %>" class="btn btn-primary">+ Yeni Kayıt</a>
    </div>

    <div class="card border-0 shadow-sm">
        <div class="card-body p-0">
            <table class="table table-hover mb-0 align-middle">
                <thead class="table-light">
                    <tr>
                        <th>#</th>
                        <th>Kurum / Okul</th>
                        <th>Pozisyon / Bölüm</th>
                        <th>Tarih</th>
                        <th>Tür</th>
                        <th class="text-end">İşlemler</th>
                    </tr>
                </thead>
                <tbody>
                    <asp:Repeater ID="rptExperiences" runat="server" OnItemCommand="rptExperiences_ItemCommand">
                        <ItemTemplate>
                            <tr>
                                <td><%# Eval("Id") %></td>
                                <td class="fw-semibold"><%# HtmlEncode(Eval("Company")) %></td>
                                <td><%# HtmlEncode(Eval("Position")) %></td>
                                <td class="small"><%# HtmlEncode(Eval("StartDate")) %> - <%# HtmlEncode(Eval("EndDate")) %></td>
                                <td>
                                    <span class='badge <%# (bool)Eval("IsEducation") ? "bg-primary" : "bg-success" %>'>
                                        <%# (bool)Eval("IsEducation") ? "Eğitim" : "Deneyim" %>
                                    </span>
                                </td>
                                <td class="text-end">
                                    <a href='<%# ResolveUrl("~/Admin/ExperienceEdit.aspx?id=" + Eval("Id")) %>' class="btn btn-sm btn-outline-warning">Düzenle</a>
                                    <asp:LinkButton ID="btnDelete" runat="server"
                                        CommandName="Delete"
                                        CommandArgument='<%# Eval("Id") %>'
                                        CssClass="btn btn-sm btn-outline-danger"
                                        OnClientClick="return confirm('Bu kaydı silmek istediğinize emin misiniz?');">Sil</asp:LinkButton>
                                </td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
                </tbody>
            </table>
        </div>
    </div>
</asp:Content>
