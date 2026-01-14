<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="StaffView.aspx.cs" Inherits="bcu_StaffView" %>

<%@ Register Src="~/includeadm/StaffView.ascx" TagPrefix="uc1" TagName="StaffView" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:StaffView runat="server" ID="StaffView" />
</asp:Content>

