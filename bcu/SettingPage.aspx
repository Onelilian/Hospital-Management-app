<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="SettingPage.aspx.cs" Inherits="bcu_SettingPage" %>

<%@ Register Src="~/includeadm/SettingsAddUC.ascx" TagPrefix="uc1" TagName="SettingsAddUC" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
<uc1:SettingsAddUC runat="server" id="SettingsAddUC" />

</asp:Content>

