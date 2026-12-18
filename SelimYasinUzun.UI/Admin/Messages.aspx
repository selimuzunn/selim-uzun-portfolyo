<%@ Page Title="Gelen Mesajlar" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="Messages.aspx.cs" Inherits="SelimYasinUzun.UI.Admin.AdminMessagesPage" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="card border-0 shadow-sm">
        <div class="card-body p-0">
            <table class="table table-hover mb-0 align-middle">
                <thead class="table-light">
                    <tr>
                        <th>Durum</th>
                        <th>Gönderen</th>
                        <th>E-posta</th>
                        <th>Konu</th>
                        <th>Tarih</th>
                        <th class="text-end">İşlemler</th>
                    </tr>
                </thead>
                <tbody>
                    <asp:Repeater ID="rptMessages" runat="server" OnItemCommand="rptMessages_ItemCommand">
                        <ItemTemplate>
                            <tr class='<%# !(bool)Eval("IsRead") ? "fw-bold" : "" %>'>
                                <td>
                                    <span class='badge <%# (bool)Eval("IsRead") ? "bg-secondary" : "bg-danger" %>'>
                                        <%# (bool)Eval("IsRead") ? "Okundu" : "Yeni" %>
                                    </span>
                                </td>
                                <td><%# HtmlEncode(Eval("Name")) %></td>
                                <td><%# HtmlEncode(Eval("Email")) %></td>
                                <td><%# HtmlEncode(Eval("Subject")) %></td>
                                <td class="small"><%# ((DateTime)Eval("CreatedDate")).ToString("dd.MM.yyyy HH:mm") %></td>
                                <td class="text-end">
                                    <a href='<%# ResolveUrl("~/Admin/MessageDetail.aspx?id=" + Eval("Id")) %>' class="btn btn-sm btn-outline-primary">Oku</a>
                                    <asp:LinkButton ID="btnDelete" runat="server"
                                        CommandName="Delete"
                                        CommandArgument='<%# Eval("Id") %>'
                                        CssClass="btn btn-sm btn-outline-danger"
                                        OnClientClick="return confirm('Bu mesajı silmek istediğinize emin misiniz?');">Sil</asp:LinkButton>
                                </td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
                </tbody>
            </table>
        </div>
    </div>
</asp:Content>
