<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="StockOnHandV.aspx.cs" Inherits="scu_StockOnHandV" %>

<%@ Register src="~/includeadm/StockOnhandView.ascx" tagname="StockOnhandView" tagprefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:StockOnhandView ID="StockOnhandView1" runat="server" />
</asp:Content>

