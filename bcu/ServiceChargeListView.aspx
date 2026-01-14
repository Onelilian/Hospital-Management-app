<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="ServiceChargeListView.aspx.cs" Inherits="bcu_ServiceChargeListView" %>

<%@ Register Src="~/includeadm/ServiceChargeListView.ascx" TagPrefix="uc1" TagName="ServiceChargeListView" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:ServiceChargeListView runat="server" ID="ServiceChargeListView" />
</asp:Content>

