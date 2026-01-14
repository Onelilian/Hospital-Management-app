<%@ Page Title="" Language="C#" MasterPageFile="~/Fin.master" AutoEventWireup="true" CodeFile="BillingPaymentonDrugsReport.aspx.cs" Inherits="Reports_BillingPaymentonDrugsReport" %>

<%@ Register Src="~/Receiptsx/BillingPaymentonDrugsReport.ascx" TagPrefix="uc1" TagName="BillingPaymentonDrugsReport" %>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:BillingPaymentonDrugsReport runat="server" ID="BillingPaymentonDrugsReport" />
</asp:Content>