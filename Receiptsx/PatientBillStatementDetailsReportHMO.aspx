<%@ Page Title="" Language="C#" MasterPageFile="~/Fin.master" AutoEventWireup="true" CodeFile="PatientBillStatementDetailsReportHMO.aspx.cs" Inherits="Reports_PatientBillStatementDetailsReportHMO" %>

<%@ Register Src="~/Receiptsx/PatientBillStatementDetailshmo.ascx" TagPrefix="uc1" TagName="PatientBillStatementDetails" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:PatientBillStatementDetails runat="server" ID="PatientBillStatementDetails" />
</asp:Content>

