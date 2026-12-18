<%@ Page Title="Yetenekler" Language="C#" MasterPageFile="~/Admin/Admin.Master" AutoEventWireup="true" CodeBehind="Skills.aspx.cs" Inherits="SelimYasinUzun.UI.Admin.AdminSkillsPage" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="d-flex justify-content-end mb-3">
        <a href="<%= ResolveUrl("~/Admin/SkillEdit.aspx") %>" class="btn btn-primary">+ Yeni Yetenek</a>
    </div>

    <div class="card border-0 shadow-sm">
        <div class="card-body p-0">
            <table class="table table-hover mb-0 align-middle">
                <thead class="table-light">
                    <tr>
                        <th>#</th>
                        <th>Yetenek</th>
                        <th>Grup</th>
                        <th>Seviye</th>
                        <th class="text-end">İşlemler</th>
                    </tr>
                </thead>
                <tbody>
                    <asp:Repeater ID="rptSkills" runat="server" OnItemCommand="rptSkills_ItemCommand">
                        <ItemTemplate>
                            <tr>
                                <td><%# Eval("Id") %></td>
                                <td class="fw-semibold"><%# HtmlEncode(Eval("Name")) %></td>
                                <td><span class="badge bg-secondary"><%# HtmlEncode(Eval("Category")) %></span></td>
                                <td style="width: 220px;">
                                    <div class="progress" style="height: 18px;">
                                        <div class="progress-bar" style='width: <%# Eval("Level") %>%;'>%<%# Eval("Level") %></div>
                                    </div>
                                </td>
                                <td class="text-end">
                                    <a href='<%# ResolveUrl("~/Admin/SkillEdit.aspx?id=" + Eval("Id")) %>' class="btn btn-sm btn-outline-warning">Düzenle</a>
                                    <asp:LinkButton ID="btnDelete" runat="server"
                                        CommandName="Delete"
                                        CommandArgument='<%# Eval("Id") %>'
                                        CssClass="btn btn-sm btn-outline-danger"
                                        OnClientClick="return confirm('Bu yeteneği silmek istediğinize emin misiniz?');">Sil</asp:LinkButton>
                                </td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
                </tbody>
            </table>
        </div>
    </div>
</asp:Content>
