<%@ Page Title="" Language="C#" MasterPageFile="~/Fin.master" AutoEventWireup="true" CodeFile="BillingPaymentonLabTestReport.aspx.cs" Inherits="Reports_BillingPaymentonLabTestReport" %>

<%@ Register Src="~/Receiptsx/BillingPaymentonLabTestReport.ascx" TagPrefix="uc1" TagName="BillingPaymentonLabTestReport" %>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:BillingPaymentonLabTestReport runat="server" ID="BillingPaymentonLabTestReport" />
</asp:Content>

