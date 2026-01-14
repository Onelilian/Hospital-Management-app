<%@ Page Title="" Language="C#" MasterPageFile="~/Fin.master" AutoEventWireup="true" CodeFile="ConsultationReceipt.aspx.cs" Inherits="bcu_Receipt" %>

<%@ Register src="~/Receiptsx/ConsultationReceipt.ascx" tagname="ConsultationReceipt" tagprefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:ConsultationReceipt ID="ConsultationReceipt1" runat="server" />
</asp:Content>