<%@ Page Title="" Language="C#" MasterPageFile="~/Fin.master" AutoEventWireup="true" CodeFile="ReceiptHistory.aspx.cs" Inherits="ReceiptHistory" %>

<%@ Register Src="~/Receiptsx/ReceiptHistoryuc.ascx" TagPrefix="uc1" TagName="ReceiptHistoryuc" %>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:ReceiptHistoryuc runat="server" ID="ReceiptHistoryuc" />
</asp:Content>