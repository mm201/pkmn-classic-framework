<%@ Page Title="" Language="C#" MasterPageFile="~/masters/MasterPage.master" AutoEventWireup="true" CodeBehind="Admins.aspx.cs" Inherits="PkmnFoundations.GTS.admin.Admins" %>
<%@ Register TagPrefix="pf" Namespace="PkmnFoundations.Web" Assembly="PkmnFoundations.Web" %>
<%@ Import Namespace="PkmnFoundations.Admin" %>
<%@ Import Namespace="PkmnFoundations.Web" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cpHead" runat="server">
    <pf:HeaderColour ID="HeaderColour1" CssClass="admin" runat="server" />
    <pf:RequireCss Key="form" CssUrl="~/css/form.css" After="main" runat="server" />
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="cpMain" runat="server">
<form id="theForm" runat="server">
    <p><asp:Literal ID="litMessage" runat="server" /></p>
    <asp:PlaceHolder ID="phInvite" Visible="false" runat="server">
        <p>Send this link to the new admin. It works once and won't be shown again:</p>
        <p class="code"><asp:Literal ID="litInviteLink" runat="server" /></p>
    </asp:PlaceHolder>

    <h2>Add an admin</h2>
    <table class="pfFormGroup pfBoxThin">
        <tr class="pfFormPair">
            <th class="pfFormKey">Level</th>
            <td class="pfFormValue">
                <asp:DropDownList ID="ddlLevel" Height="24px" runat="server">
                    <asp:ListItem Value="Moderator">Moderator</asp:ListItem>
                    <asp:ListItem Value="Administrator">Administrator</asp:ListItem>
                </asp:DropDownList>
                <asp:Button ID="btnInvite" Text="Create invite" OnClick="btnInvite_Click" runat="server" />
            </td>
        </tr>
    </table>
    <p>Moderators can remove Pokémon from the GTS and ban trainers. Administrators can also add and remove admins.</p>

    <h2>Admins</h2>
    <asp:Repeater ID="rptAdmins" OnItemCommand="rptAdmins_ItemCommand" runat="server">
        <HeaderTemplate>
            <table class="pfFormGroup pfBoxThin">
                <tr>
                    <th class="pfFormKey">Username</th>
                    <th class="pfFormKey">Level</th>
                    <th class="pfFormKey">Added</th>
                    <th class="pfFormKey"></th>
                </tr>
        </HeaderTemplate>
        <ItemTemplate>
                <tr class="pfFormPair">
                    <td class="pfFormValue"><%# Common.HtmlEncode(((WebAdmin)Container.DataItem).Username) %></td>
                    <td class="pfFormValue"><%# ((WebAdmin)Container.DataItem).Level %></td>
                    <td class="pfFormValue"><%# FormatDate(((WebAdmin)Container.DataItem).TimeAdded) %></td>
                    <td class="pfFormValue">
                        <asp:Button Text='<%# ((WebAdmin)Container.DataItem).Level == AdminLevels.Administrator ? "Make moderator" : "Make administrator" %>' CommandName='<%# ((WebAdmin)Container.DataItem).Level == AdminLevels.Administrator ? "Demote" : "Promote" %>' CommandArgument='<%# ((WebAdmin)Container.DataItem).ID %>'
                            OnClientClick="return confirm('Change this admin\'s level?');" runat="server" />
                        <asp:Button Text="Remove" CommandName="Remove" CommandArgument='<%# ((WebAdmin)Container.DataItem).ID %>'
                            OnClientClick="return confirm('Remove this admin?');" runat="server" />
                    </td>
                </tr>
        </ItemTemplate>
        <FooterTemplate>
            </table>
        </FooterTemplate>
    </asp:Repeater>

    <asp:PlaceHolder ID="phInvites" runat="server">
    <h2>Pending invites</h2>
    <asp:Repeater ID="rptInvites" OnItemCommand="rptInvites_ItemCommand" runat="server">
        <HeaderTemplate>
            <table class="pfFormGroup pfBoxThin">
                <tr>
                    <th class="pfFormKey">Level</th>
                    <th class="pfFormKey">Created by</th>
                    <th class="pfFormKey">Expires</th>
                    <th class="pfFormKey"></th>
                </tr>
        </HeaderTemplate>
        <ItemTemplate>
                <tr class="pfFormPair">
                    <td class="pfFormValue"><%# ((AdminInvite)Container.DataItem).Level %></td>
                    <td class="pfFormValue"><%# Common.HtmlEncode(((AdminInvite)Container.DataItem).CreatedBy) %></td>
                    <td class="pfFormValue"><%# FormatDate(((AdminInvite)Container.DataItem).Expires) %></td>
                    <td class="pfFormValue">
                        <asp:Button Text="Revoke" CommandName="Revoke" CommandArgument='<%# ((AdminInvite)Container.DataItem).ID %>'
                            OnClientClick="return confirm('Revoke this invite?');" runat="server" />
                    </td>
                </tr>
        </ItemTemplate>
        <FooterTemplate>
            </table>
        </FooterTemplate>
    </asp:Repeater>
    </asp:PlaceHolder>
</form>
</asp:Content>
