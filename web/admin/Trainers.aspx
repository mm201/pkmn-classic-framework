<%@ Page Title="" Language="C#" MasterPageFile="~/masters/MasterPage.master" AutoEventWireup="true" CodeBehind="Trainers.aspx.cs" Inherits="PkmnFoundations.GTS.admin.Trainers" %>
<%@ Register TagPrefix="pf" Namespace="PkmnFoundations.Web" Assembly="PkmnFoundations.Web" %>
<%@ Import Namespace="PkmnFoundations.Web" %>
<%@ Import Namespace="PkmnFoundations.Wfc" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cpHead" runat="server">
    <pf:HeaderColour ID="HeaderColour1" CssClass="admin" runat="server" />
    <pf:RequireCss Key="form" CssUrl="~/css/form.css" After="main" runat="server" />
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="cpMain" runat="server">
<form id="theForm" runat="server">
    <table class="pfFormGroup pfBoxThin">
        <tr class="pfFormPair">
            <th class="pfFormKey">pid or trainer name</th>
            <td class="pfFormValue">
                <asp:TextBox ID="txtSearch" MaxLength="11" runat="server" />
                <asp:Button ID="btnSearch" Text="Search" OnClick="btnSearch_Click" runat="server" />
            </td>
        </tr>
    </table>
    <p>Names have to match exactly, including upper and lower case.</p>

    <asp:PlaceHolder ID="phNone" Visible="false" runat="server">
        <p>No trainers were found matching these terms.</p>
    </asp:PlaceHolder>

    <asp:PlaceHolder ID="phTrainers" Visible="false" runat="server">
    <h2>Trainers</h2>
    <asp:Repeater ID="rptTrainers" runat="server">
        <HeaderTemplate>
            <table class="pfFormGroup pfBoxThin">
                <tr>
                    <th class="pfFormKey">pid</th>
                    <th class="pfFormKey">Name</th>
                    <th class="pfFormKey">Generation</th>
                    <th class="pfFormKey">Console</th>
                    <th class="pfFormKey">Last seen</th>
                    <th class="pfFormKey">Status</th>
                    <th class="pfFormKey"></th>
                </tr>
        </HeaderTemplate>
        <ItemTemplate>
                <tr class="pfFormPair">
                    <td class="pfFormValue"><a href="Trainers.aspx?pid=<%# ((TrainerSummary)Container.DataItem).PID %>"><%# ((TrainerSummary)Container.DataItem).PID %></a></td>
                    <td class="pfFormValue"><%# Common.HtmlEncode(((TrainerSummary)Container.DataItem).Name) %></td>
                    <td class="pfFormValue"><%# (int)((TrainerSummary)Container.DataItem).Generation %></td>
                    <td class="pfFormValue"><%# CreateConsole(((TrainerSummary)Container.DataItem)) %></td>
                    <td class="pfFormValue"><%# CreateLastSeen(((TrainerSummary)Container.DataItem)) %></td>
                    <td class="pfFormValue"><%# CreateStatus(((TrainerSummary)Container.DataItem)) %></td>
                    <td class="pfFormValue">
                        <a href="Bans.aspx?pid=<%# ((TrainerSummary)Container.DataItem).PID %>">Ban</a>
                    </td>
                </tr>
        </ItemTemplate>
        <FooterTemplate>
            </table>
        </FooterTemplate>
    </asp:Repeater>
    </asp:PlaceHolder>

    <asp:PlaceHolder ID="phTrades" Visible="false" runat="server">
    <h2>GTS Pokémon</h2>
    <asp:Repeater ID="rptTrades" runat="server">
        <HeaderTemplate>
            <table class="pfFormGroup pfBoxThin">
                <tr>
                    <th class="pfFormKey">Species</th>
                    <th class="pfFormKey">Level</th>
                    <th class="pfFormKey">Generation</th>
                    <th class="pfFormKey">Status</th>
                    <th class="pfFormKey">Deposited</th>
                    <th class="pfFormKey"></th>
                </tr>
        </HeaderTemplate>
        <ItemTemplate>
                <tr class="pfFormPair">
                    <td class="pfFormValue"><%# CreateSpecies(((GtsRecordBase)Container.DataItem)) %></td>
                    <td class="pfFormValue"><%# CreateLevel(((GtsRecordBase)Container.DataItem)) %></td>
                    <td class="pfFormValue"><%# CreateGeneration(((GtsRecordBase)Container.DataItem)) %></td>
                    <td class="pfFormValue"><%# CreateType(((GtsRecordBase)Container.DataItem)) %></td>
                    <td class="pfFormValue"><%# FormatDate(((GtsRecordBase)Container.DataItem).TimeDeposited) %></td>
                    <td class="pfFormValue"><%# CreateDetails(((GtsRecordBase)Container.DataItem)) %></td>
                </tr>
        </ItemTemplate>
        <FooterTemplate>
            </table>
        </FooterTemplate>
    </asp:Repeater>
    </asp:PlaceHolder>
</form>
</asp:Content>
