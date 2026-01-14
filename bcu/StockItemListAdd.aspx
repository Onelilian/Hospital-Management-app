<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="StockItemListAdd.aspx.cs" Inherits="scu_StockItemListAdd" %>

<%@ Register src="~/includeadm/stockitemlistAdd.ascx" tagname="stockitemlistAdd" tagprefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:stockitemlistAdd ID="stockitemlistAdd1" runat="server" />
</asp:Content>

