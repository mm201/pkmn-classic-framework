<%@ Page Title="" Language="C#" MasterPageFile="~/masters/MasterPage.master" AutoEventWireup="true" CodeBehind="Register.aspx.cs" Inherits="PkmnFoundations.Web.account.Register" %>
<%@ Register TagPrefix="pf" Namespace="PkmnFoundations.Web" Assembly="PkmnFoundations.Web" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cpHead" runat="server">
    <pf:HeaderColour ID="HeaderColour1" CssClass="admin" runat="server" />
    <pf:RequireCss Key="form" CssUrl="~/css/form.css" After="main" runat="server" />
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="cpMain" runat="server">
<form id="theForm" runat="server">
    <p><asp:Literal ID="litMessage" runat="server" /></p>
    <asp:PlaceHolder ID="phRegister" runat="server">
    <table class="pfFormGroup pfBoxThin">
        <tr class="pfFormPair">
            <th class="pfFormKey">Invite code</th>
            <td class="pfFormValue">
                <asp:TextBox ID="txtCode" Width="20em" runat="server" />
            </td>
        </tr>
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
            <th class="pfFormKey">Confirm password</th>
            <td class="pfFormValue">
                <asp:TextBox ID="txtConfirm" TextMode="Password" runat="server" />
            </td>
        </tr>
        <tr class="pfFormPair">
            <th class="pfFormKey"></th>
            <td class="pfFormValue">
                <asp:Button ID="btnRegister" Text="Register" OnClick="btnRegister_Click" runat="server" />
            </td>
        </tr>
    </table>
    </asp:PlaceHolder>
    <asp:PlaceHolder ID="phDone" Visible="false" runat="server">
        <p>Your account is ready. <asp:HyperLink ID="hlLogin" NavigateUrl="~/account/Login.aspx" Text="Log in" runat="server" /></p>
    </asp:PlaceHolder>
</form>
</asp:Content>
