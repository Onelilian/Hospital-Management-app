<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="SupplierAdd.aspx.cs" Inherits="bcu_SupplierAdd" %>

<%@ Register Src="~/includeadm/SupplierAdd.ascx" TagPrefix="uc1" TagName="SupplierAdd" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:SupplierAdd runat="server" ID="SupplierAdd" />
</asp:Content>

