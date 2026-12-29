<%@ Page Title="" Language="C#" MasterPageFile="~/masters/MasterPage.master" AutoEventWireup="true" CodeBehind="Log.aspx.cs" Inherits="PkmnFoundations.GTS.admin.Log" %>
<%@ Register TagPrefix="pf" Namespace="PkmnFoundations.Web" Assembly="PkmnFoundations.Web" %>
<%@ Import Namespace="PkmnFoundations.Admin" %>
<%@ Import Namespace="PkmnFoundations.Web" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cpHead" runat="server">
    <pf:HeaderColour ID="HeaderColour1" CssClass="admin" runat="server" />
    <pf:RequireCss Key="form" CssUrl="~/css/form.css" After="main" runat="server" />
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="cpMain" runat="server">
<form id="theForm" runat="server">
    <h2>Moderation log</h2>
    <asp:Repeater ID="rptLog" runat="server">
        <HeaderTemplate>
            <table class="pfFormGroup pfBoxThin">
                <tr>
                    <th class="pfFormKey">Date</th>
                    <th class="pfFormKey">Admin</th>
                    <th class="pfFormKey">Action</th>
                    <th class="pfFormKey">Details</th>
                </tr>
        </HeaderTemplate>
        <ItemTemplate>
                <tr class="pfFormPair">
                    <td class="pfFormValue"><%# FormatDate(((ModerationLogEntry)Container.DataItem).TimeAdded) %></td>
                    <td class="pfFormValue"><%# Common.HtmlEncode(((ModerationLogEntry)Container.DataItem).Username) %></td>
                    <td class="pfFormValue"><%# Common.HtmlEncode(((ModerationLogEntry)Container.DataItem).Action) %></td>
                    <td class="pfFormValue"><%# Common.HtmlEncode(((ModerationLogEntry)Container.DataItem).Details) %></td>
                </tr>
        </ItemTemplate>
        <FooterTemplate>
            </table>
        </FooterTemplate>
    </asp:Repeater>
</form>
</asp:Content>
