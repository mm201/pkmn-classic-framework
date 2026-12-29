<%@ Page Title="" Language="C#" MasterPageFile="~/masters/MasterPage.master" AutoEventWireup="true" CodeBehind="Names.aspx.cs" Inherits="PkmnFoundations.GTS.admin.Names" %>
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
    <h2>Add a name</h2>
    <table class="pfFormGroup pfBoxThin">
        <tr class="pfFormPair">
            <th class="pfFormKey">Name</th>
            <td class="pfFormValue">
                <asp:TextBox ID="txtName" MaxLength="10" runat="server" />
            </td>
        </tr>
        <tr class="pfFormPair">
            <th class="pfFormKey">Reason</th>
            <td class="pfFormValue">
                <asp:TextBox ID="txtReason" MaxLength="200" Width="30em" runat="server" />
            </td>
        </tr>
        <tr class="pfFormPair">
            <th class="pfFormKey"></th>
            <td class="pfFormValue">
                <asp:Button ID="btnBlock" Text="Block" OnClick="btnBlock_Click" runat="server" />
                <asp:Button ID="btnAllow" Text="Allow" OnClick="btnAllow_Click" runat="server" />
            </td>
        </tr>
    </table>
    <p>These lists apply to nicknames, OT names and trainer names. Upper and lower case, spaces and punctuation don't matter.</p>

    <h2>Import a list</h2>
    <table class="pfFormGroup pfBoxThin">
        <tr class="pfFormPair">
            <th class="pfFormKey">Names</th>
            <td class="pfFormValue">
                <asp:TextBox ID="txtImport" TextMode="MultiLine" Width="30em" Height="12em" runat="server" />
            </td>
        </tr>
        <tr class="pfFormPair">
            <th class="pfFormKey">Reason</th>
            <td class="pfFormValue">
                <asp:TextBox ID="txtImportReason" MaxLength="200" Width="30em" runat="server" />
            </td>
        </tr>
        <tr class="pfFormPair">
            <th class="pfFormKey"></th>
            <td class="pfFormValue">
                <asp:Button ID="btnImportBlock" Text="Block all" OnClick="btnImportBlock_Click" runat="server" />
                <asp:Button ID="btnImportAllow" Text="Allow all" OnClick="btnImportAllow_Click" runat="server" />
            </td>
        </tr>
    </table>
    <p>Put each name on its own line. Names which are already on the list or longer than 10 characters are skipped.</p>

    <h2>Test a name</h2>
    <table class="pfFormGroup pfBoxThin">
        <tr class="pfFormPair">
            <th class="pfFormKey">Name</th>
            <td class="pfFormValue">
                <asp:TextBox ID="txtTest" MaxLength="10" runat="server" />
                <asp:Button ID="btnTest" Text="Test" OnClick="btnTest_Click" runat="server" />
            </td>
        </tr>
    </table>
    <p><asp:Literal ID="litTest" EnableViewState="false" runat="server" /></p>

    <h2>GTS Pokémon with blocked names</h2>
    <p>Pokémon which were already on the GTS aren't blocked by changes to these lists. This finds them so you can remove them.</p>
    <p><asp:Button ID="btnCheckGts" Text="Check the GTS" OnClick="btnCheckGts_Click" runat="server" /></p>
    <p><asp:Literal ID="litGts" EnableViewState="false" runat="server" /></p>
    <asp:Repeater ID="rptGts" EnableViewState="false" runat="server">
        <HeaderTemplate>
            <table class="pfFormGroup pfBoxThin">
                <tr>
                    <th class="pfFormKey">Species</th>
                    <th class="pfFormKey">Generation</th>
                    <th class="pfFormKey">pid</th>
                    <th class="pfFormKey">Blocked names</th>
                    <th class="pfFormKey"></th>
                </tr>
        </HeaderTemplate>
        <ItemTemplate>
                <tr class="pfFormPair">
                    <td class="pfFormValue"><%# CreateSpecies(((GtsRecordBase)Container.DataItem)) %></td>
                    <td class="pfFormValue"><%# CreateGeneration(((GtsRecordBase)Container.DataItem)) %></td>
                    <td class="pfFormValue"><%# ((GtsRecordBase)Container.DataItem).PID %></td>
                    <td class="pfFormValue"><%# CreateBlockedNames(((GtsRecordBase)Container.DataItem)) %></td>
                    <td class="pfFormValue"><%# CreateDetails(((GtsRecordBase)Container.DataItem)) %></td>
                </tr>
        </ItemTemplate>
        <FooterTemplate>
            </table>
        </FooterTemplate>
    </asp:Repeater>

    <h2>Block list</h2>
    <p>Pokémon can't be traded on the GTS if one of their names has any of these anywhere in it.</p>
    <asp:PlaceHolder ID="phNoneBlocked" runat="server">
        <p>No names are blocked.</p>
    </asp:PlaceHolder>
    <asp:Repeater ID="rptBlocked" OnItemCommand="rptBlocked_ItemCommand" runat="server">
        <HeaderTemplate>
            <table class="pfFormGroup pfBoxThin">
                <tr>
                    <th class="pfFormKey">Name</th>
                    <th class="pfFormKey">Reason</th>
                    <th class="pfFormKey"></th>
                </tr>
        </HeaderTemplate>
        <ItemTemplate>
                <tr class="pfFormPair">
                    <td class="pfFormValue"><%# Common.HtmlEncode(((KeyValuePair<string, string>)Container.DataItem).Key) %></td>
                    <td class="pfFormValue"><%# Common.HtmlEncode(((KeyValuePair<string, string>)Container.DataItem).Value) %></td>
                    <td class="pfFormValue">
                        <asp:Button Text="Remove" CommandName="Remove" CommandArgument='<%# ((KeyValuePair<string, string>)Container.DataItem).Key %>'
                            OnClientClick="return confirm('Remove this name from the block list?');" runat="server" />
                    </td>
                </tr>
        </ItemTemplate>
        <FooterTemplate>
            </table>
        </FooterTemplate>
    </asp:Repeater>

    <h2>Allow list</h2>
    <p>These names are always fine, even if they have something from the block list in them. The whole name has to match.</p>
    <asp:PlaceHolder ID="phNoneAllowed" runat="server">
        <p>No names are on the allow list.</p>
    </asp:PlaceHolder>
    <asp:Repeater ID="rptAllowed" OnItemCommand="rptAllowed_ItemCommand" runat="server">
        <HeaderTemplate>
            <table class="pfFormGroup pfBoxThin">
                <tr>
                    <th class="pfFormKey">Name</th>
                    <th class="pfFormKey">Reason</th>
                    <th class="pfFormKey"></th>
                </tr>
        </HeaderTemplate>
        <ItemTemplate>
                <tr class="pfFormPair">
                    <td class="pfFormValue"><%# Common.HtmlEncode(((KeyValuePair<string, string>)Container.DataItem).Key) %></td>
                    <td class="pfFormValue"><%# Common.HtmlEncode(((KeyValuePair<string, string>)Container.DataItem).Value) %></td>
                    <td class="pfFormValue">
                        <asp:Button Text="Remove" CommandName="Remove" CommandArgument='<%# ((KeyValuePair<string, string>)Container.DataItem).Key %>'
                            OnClientClick="return confirm('Remove this name from the allow list?');" runat="server" />
                    </td>
                </tr>
        </ItemTemplate>
        <FooterTemplate>
            </table>
        </FooterTemplate>
    </asp:Repeater>
</form>
</asp:Content>
