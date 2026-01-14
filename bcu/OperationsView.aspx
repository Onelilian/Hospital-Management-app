<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="OperationsView.aspx.cs" Inherits="bcu_OperationsView" %>

<%@ Register Src="~/includeadm/OperationsViewuc.ascx" TagPrefix="uc1" TagName="OperationsViewuc" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:OperationsViewuc runat="server" ID="OperationsViewuc" />
</asp:Content>

