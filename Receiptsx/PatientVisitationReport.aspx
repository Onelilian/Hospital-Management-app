<%@ Page Title="" Language="C#" MasterPageFile="~/Fin.master" AutoEventWireup="true" CodeFile="PatientVisitationReport.aspx.cs" Inherits="AA_PatientVisitationReport" %>

<%@ Register Src="~/Receiptsx/PatientVisitationReportuc.ascx" TagPrefix="uc1" TagName="PatientVisitationReportuc" %>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:PatientVisitationReportuc runat="server" ID="PatientVisitationReportuc" />
</asp:Content>

