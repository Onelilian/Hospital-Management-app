<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="TimeSettingAdd.aspx.cs" Inherits="StaffAttend_TimeSettingAdd" %>

<%@ Register Src="~/StaffAttend/TimeSettingAdduc.ascx" TagPrefix="uc1" TagName="TimeSettingAdduc" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:TimeSettingAdduc runat="server" id="TimeSettingAdduc" />
</asp:Content>

