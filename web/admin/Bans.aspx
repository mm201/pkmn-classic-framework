<%@ Page Title="" Language="C#" MasterPageFile="~/masters/MasterPage.master" AutoEventWireup="true" CodeBehind="Bans.aspx.cs" Inherits="PkmnFoundations.GTS.admin.Bans" %>
<%@ Register TagPrefix="pf" Namespace="PkmnFoundations.Web" Assembly="PkmnFoundations.Web" %>
<%@ Import Namespace="System.Collections.Generic" %>
<%@ Import Namespace="PkmnFoundations.Web" %>
<%@ Import Namespace="PkmnFoundations.Wfc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cpHead" runat="server">
    <pf:HeaderColour ID="HeaderColour1" CssClass="admin" runat="server" />
    <pf:RequireCss Key="form" CssUrl="~/css/form.css" After="main" runat="server" />
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="cpMain" runat="server">
<form id="theForm" runat="server">
    <p><asp:Literal ID="litMessage" runat="server" /></p>
    <h2>Ban a trainer</h2>
    <table class="pfFormGroup pfBoxThin">
        <tr class="pfFormPair">
            <th class="pfFormKey">pid</th>
            <td class="pfFormValue">
                <asp:TextBox ID="txtPid" MaxLength="11" runat="server" />
            </td>
        </tr>
        <tr class="pfFormPair">
            <th class="pfFormKey">Reason</th>
            <td class="pfFormValue">
                <asp:TextBox ID="txtReason" MaxLength="200" Width="30em" runat="server" />
            </td>
        </tr>
        <tr class="pfFormPair">
            <th class="pfFormKey">Length</th>
            <td class="pfFormValue">
                <asp:DropDownList ID="ddlLength" Height="24px" runat="server">
                    <asp:ListItem Value="1">1 day</asp:ListItem>
                    <asp:ListItem Value="7">1 week</asp:ListItem>
                    <asp:ListItem Value="30">30 days</asp:ListItem>
                    <asp:ListItem Value="0">Permanent</asp:ListItem>
                </asp:DropDownList>
            </td>
        </tr>
        <tr class="pfFormPair">
            <th class="pfFormKey">Console</th>
            <td class="pfFormValue">
                <asp:CheckBox ID="chkConsole" Text="Also ban this trainer's console" runat="server" />
            </td>
        </tr>
        <tr class="pfFormPair">
            <th class="pfFormKey"></th>
            <td class="pfFormValue">
                <asp:Button ID="btnBan" Text="Ban" OnClick="btnBan_Click" runat="server" />
            </td>
        </tr>
    </table>
    <p>Banned trainers can't use the GTS or any other online features of this server. Banning again can make a ban longer, but not shorter.</p>
    <p>Banning a console bans every trainer who uses it.</p>

    <h2>Banned trainers</h2>
    <asp:PlaceHolder ID="phNone" runat="server">
        <p>No trainers are banned.</p>
    </asp:PlaceHolder>
    <asp:Repeater ID="rptBans" OnItemCommand="rptBans_ItemCommand" runat="server">
        <HeaderTemplate>
            <table class="pfFormGroup pfBoxThin">
                <tr>
                    <th class="pfFormKey">pid</th>
                    <th class="pfFormKey">Reason</th>
                    <th class="pfFormKey">Expires</th>
                    <th class="pfFormKey"></th>
                </tr>
        </HeaderTemplate>
        <ItemTemplate>
                <tr class="pfFormPair">
                    <td class="pfFormValue"><%# ((KeyValuePair<int, BanStatus>)Container.DataItem).Key %></td>
                    <td class="pfFormValue"><%# Common.HtmlEncode(((KeyValuePair<int, BanStatus>)Container.DataItem).Value.Reason) %></td>
                    <td class="pfFormValue"><%# FormatDate(((KeyValuePair<int, BanStatus>)Container.DataItem).Value.Expires) %></td>
                    <td class="pfFormValue">
                        <asp:Button Text="Lift ban" CommandName="Lift" CommandArgument='<%# ((KeyValuePair<int, BanStatus>)Container.DataItem).Key %>'
                            OnClientClick="return confirm('Lift this ban?');" runat="server" />
                    </td>
                </tr>
        </ItemTemplate>
        <FooterTemplate>
            </table>
        </FooterTemplate>
    </asp:Repeater>

    <asp:PlaceHolder ID="phConsoles" runat="server">
    <h2>Banned consoles</h2>
    <asp:Repeater ID="rptConsoles" OnItemCommand="rptConsoles_ItemCommand" runat="server">
        <HeaderTemplate>
            <table class="pfFormGroup pfBoxThin">
                <tr>
                    <th class="pfFormKey">MAC address</th>
                    <th class="pfFormKey">Reason</th>
                    <th class="pfFormKey">Expires</th>
                    <th class="pfFormKey"></th>
                </tr>
        </HeaderTemplate>
        <ItemTemplate>
                <tr class="pfFormPair">
                    <td class="pfFormValue"><%# AdminHelper.FormatMacAddress(((KeyValuePair<byte[], BanStatus>)Container.DataItem).Key) %></td>
                    <td class="pfFormValue"><%# Common.HtmlEncode(((KeyValuePair<byte[], BanStatus>)Container.DataItem).Value.Reason) %></td>
                    <td class="pfFormValue"><%# FormatDate(((KeyValuePair<byte[], BanStatus>)Container.DataItem).Value.Expires) %></td>
                    <td class="pfFormValue">
                        <asp:Button Text="Lift ban" CommandName="Lift" CommandArgument='<%# AdminHelper.FormatMacAddress(((KeyValuePair<byte[], BanStatus>)Container.DataItem).Key) %>'
                            OnClientClick="return confirm('Lift this ban?');" runat="server" />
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
