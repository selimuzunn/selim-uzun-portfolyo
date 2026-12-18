<%@ Page Title="Kategoriler" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="Categories.aspx.cs" Inherits="SelimYasinUzun.UI.Admin.AdminCategoriesPage" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="d-flex justify-content-end mb-3">
        <a href="<%= ResolveUrl("~/Admin/CategoryEdit.aspx") %>" class="btn btn-primary">+ Yeni Kategori</a>
    </div>

    <div class="card border-0 shadow-sm">
        <div class="card-body p-0">
            <table class="table table-hover mb-0 align-middle">
                <thead class="table-light">
                    <tr>
                        <th>#</th>
                        <th>Kategori Adı</th>
                        <th>Proje Sayısı</th>
                        <th class="text-end">İşlemler</th>
                    </tr>
                </thead>
                <tbody>
                    <asp:Repeater ID="rptCategories" runat="server" OnItemCommand="rptCategories_ItemCommand">
                        <ItemTemplate>
                            <tr>
                                <td><%# Eval("Id") %></td>
                                <td><%# HtmlEncode(Eval("Name")) %></td>
                                <td><span class="badge bg-secondary"><%# Eval("ProjectCount") %></span></td>
                                <td class="text-end">
                                    <a href='<%# ResolveUrl("~/Admin/CategoryEdit.aspx?id=" + Eval("Id")) %>' class="btn btn-sm btn-outline-warning">Düzenle</a>
                                    <asp:LinkButton ID="btnDelete" runat="server"
                                        CommandName="Delete"
                                        CommandArgument='<%# Eval("Id") %>'
                                        CssClass="btn btn-sm btn-outline-danger"
                                        OnClientClick="return confirm('Bu kategoriyi silmek istediğinize emin misiniz?');">Sil</asp:LinkButton>
                                </td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
                </tbody>
            </table>
        </div>
    </div>
</asp:Content>
