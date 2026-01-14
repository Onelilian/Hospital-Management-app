<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="ServiceChargeListAdd.aspx.cs" Inherits="bcu_ServiceChargeListAdd" %>

<%@ Register Src="~/includeadm/ServiceChargeListAdd.ascx" TagPrefix="uc1" TagName="ServiceChargeListAdd" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:ServiceChargeListAdd runat="server" ID="ServiceChargeListAdd" />
</asp:Content>

