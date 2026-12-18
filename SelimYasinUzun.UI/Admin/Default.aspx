<%@ Page Title="Genel Bakış" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="SelimYasinUzun.UI.Admin.DashboardPage" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="row g-3 mb-4">
        <div class="col-md-3">
            <div class="card border-0 shadow-sm">
                <div class="card-body">
                    <div class="text-muted small">Toplam Proje</div>
                    <div class="fs-2 fw-bold text-primary"><asp:Literal ID="litProjectCount" runat="server" /></div>
                </div>
            </div>
        </div>
        <div class="col-md-3">
            <div class="card border-0 shadow-sm">
                <div class="card-body">
                    <div class="text-muted small">Kategori</div>
                    <div class="fs-2 fw-bold text-info"><asp:Literal ID="litCategoryCount" runat="server" /></div>
                </div>
            </div>
        </div>
        <div class="col-md-3">
            <div class="card border-0 shadow-sm">
                <div class="card-body">
                    <div class="text-muted small">Yetenek</div>
                    <div class="fs-2 fw-bold text-success"><asp:Literal ID="litSkillCount" runat="server" /></div>
                </div>
            </div>
        </div>
        <div class="col-md-3">
            <div class="card border-0 shadow-sm">
                <div class="card-body">
                    <div class="text-muted small">Okunmamış Mesaj</div>
                    <div class="fs-2 fw-bold text-danger"><asp:Literal ID="litUnreadMessageCount" runat="server" /></div>
                </div>
            </div>
        </div>
    </div>

    <div class="card border-0 shadow-sm">
        <div class="card-header bg-white d-flex justify-content-between align-items-center">
            <h6 class="fw-bold mb-0">Son Gelen Mesajlar</h6>
            <a href="<%= ResolveUrl("~/Admin/Messages.aspx") %>" class="btn btn-sm btn-outline-primary">Tümünü Gör</a>
        </div>
        <div class="card-body p-0">
            <table class="table table-hover mb-0">
                <thead class="table-light">
                    <tr>
                        <th>Gönderen</th>
                        <th>Konu</th>
                        <th>Tarih</th>
                        <th>Durum</th>
                        <th></th>
                    </tr>
                </thead>
                <tbody>
                    <asp:Repeater ID="rptRecentMessages" runat="server">
                        <ItemTemplate>
                            <tr>
                                <td><%# HtmlEncode(Eval("Name")) %></td>
                                <td><%# HtmlEncode(Eval("Subject")) %></td>
                                <td><%# ((DateTime)Eval("CreatedDate")).ToString("dd.MM.yyyy HH:mm") %></td>
                                <td>
                                    <span class='badge <%# (bool)Eval("IsRead") ? "bg-secondary" : "bg-danger" %>'>
                                        <%# (bool)Eval("IsRead") ? "Okundu" : "Yeni" %>
                                    </span>
                                </td>
                                <td class="text-end">
                                    <a href='<%# ResolveUrl("~/Admin/MessageDetail.aspx?id=" + Eval("Id")) %>' class="btn btn-sm btn-outline-primary">Oku</a>
                                </td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
                </tbody>
            </table>
        </div>
    </div>
</asp:Content>
