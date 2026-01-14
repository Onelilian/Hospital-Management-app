<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="BillPaymentAdd.aspx.cs" Inherits="bcu_BillPaymentAdd" %>

<%@ Register src="../includeadm/paymentadd.ascx" tagname="paymentadd" tagprefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:paymentadd ID="paymentadd1" runat="server" />
</asp:Content>

