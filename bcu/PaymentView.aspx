<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="PaymentView.aspx.cs" Inherits="bcu_PaymentView" %>

<%@ Register Src="~/includeadm/paymentview.ascx" TagPrefix="uc1" TagName="paymentview" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:paymentview runat="server" ID="paymentview" />
</asp:Content>

