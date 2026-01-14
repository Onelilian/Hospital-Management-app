<%@ Page Title="" Language="C#" MasterPageFile="~/Fin.master" AutoEventWireup="true" CodeFile="Receipt.aspx.cs" Inherits="bcu_Receipt" %>

<%@ Register src="~/Receiptsx/Reciept.ascx" tagname="Reciept" tagprefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:Reciept ID="Reciept1" runat="server" />
</asp:Content>

