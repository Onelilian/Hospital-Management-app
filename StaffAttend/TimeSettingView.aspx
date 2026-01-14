<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="TimeSettingView.aspx.cs" Inherits="StaffAttend_TimeSettingView" %>

<%@ Register Src="~/StaffAttend/TimeSettingViewuc.ascx" TagPrefix="uc1" TagName="TimeSettingViewuc" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:TimeSettingViewuc runat="server" id="TimeSettingViewuc" />
</asp:Content>

