<%@ Page Title="" Language="C#" MasterPageFile="~/masters/MasterPage.master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="PkmnFoundations.Web.account.Login" %>
<%@ Register TagPrefix="pf" Namespace="PkmnFoundations.Web" Assembly="PkmnFoundations.Web" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cpHead" runat="server">
    <pf:HeaderColour ID="HeaderColour1" CssClass="admin" runat="server" />
    <pf:RequireCss Key="form" CssUrl="~/css/form.css" After="main" runat="server" />
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="cpMain" runat="server">
<form id="theForm" runat="server">
    <p><asp:Literal ID="litMessage" runat="server" /></p>
    <asp:PlaceHolder ID="phLogin" runat="server">
    <table class="pfFormGroup pfBoxThin">
        <tr class="pfFormPair">
            <th class="pfFormKey">Username</th>
            <td class="pfFormValue">
                <asp:TextBox ID="txtUsername" MaxLength="32" runat="server" />
            </td>
        </tr>
        <tr class="pfFormPair">
            <th class="pfFormKey">Password</th>
            <td class="pfFormValue">
                <asp:TextBox ID="txtPassword" TextMode="Password" runat="server" />
            </td>
        </tr>
        <tr class="pfFormPair">
            <th class="pfFormKey"></th>
            <td class="pfFormValue">
                <asp:Button ID="btnLogin" Text="Log in" OnClick="btnLogin_Click" runat="server" />
            </td>
        </tr>
    </table>
    </asp:PlaceHolder>
    <asp:PlaceHolder ID="phLogout" runat="server">
        <p>You are logged in as <strong><asp:Literal ID="litUsername" runat="server" /></strong> (<asp:Literal ID="litLevel" runat="server" />).</p>
        <asp:Button ID="btnLogout" Text="Log out" OnClick="btnLogout_Click" runat="server" />
    </asp:PlaceHolder>
</form>
</asp:Content>
