<%@ Page Title="Projeler" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="Projects.aspx.cs" Inherits="SelimYasinUzun.UI.Admin.AdminProjectsPage" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="d-flex justify-content-end mb-3">
        <a href="<%= ResolveUrl("~/Admin/ProjectEdit.aspx") %>" class="btn btn-primary">+ Yeni Proje</a>
    </div>

    <div class="card border-0 shadow-sm">
        <div class="card-body p-0">
            <table class="table table-hover mb-0 align-middle">
                <thead class="table-light">
                    <tr>
                        <th>#</th>
                        <th>Başlık</th>
                        <th>Kategori</th>
                        <th>Teknolojiler</th>
                        <th class="text-end">İşlemler</th>
                    </tr>
                </thead>
                <tbody>
                    <asp:Repeater ID="rptProjects" runat="server" OnItemCommand="rptProjects_ItemCommand">
                        <ItemTemplate>
                            <tr>
                                <td><%# Eval("Id") %></td>
                                <td class="fw-semibold"><%# HtmlEncode(Eval("Title")) %></td>
                                <td><span class="badge bg-info text-dark"><%# HtmlEncode(Eval("CategoryName")) %></span></td>
                                <td class="small text-muted"><%# HtmlEncode(Eval("Technologies")) %></td>
                                <td class="text-end">
                                    <a href='<%# ResolveUrl("~/Admin/ProjectEdit.aspx?id=" + Eval("Id")) %>' class="btn btn-sm btn-outline-warning">Düzenle</a>
                                    <asp:LinkButton ID="btnDelete" runat="server"
                                        CommandName="Delete"
                                        CommandArgument='<%# Eval("Id") %>'
                                        CssClass="btn btn-sm btn-outline-danger"
                                        OnClientClick="return confirm('Bu projeyi silmek istediğinize emin misiniz?');">Sil</asp:LinkButton>
                                </td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
                </tbody>
            </table>
        </div>
    </div>
</asp:Content>
