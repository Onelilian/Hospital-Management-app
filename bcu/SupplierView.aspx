<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="SupplierView.aspx.cs" Inherits="bcu_SupplierView" %>

<%@ Register Src="~/includeadm/SupplierView.ascx" TagPrefix="uc1" TagName="SupplierView" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:SupplierView runat="server" ID="SupplierView" />
</asp:Content>

