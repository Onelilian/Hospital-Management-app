<%@ Page Title="" Language="C#" MasterPageFile="~/Fin.master" AutoEventWireup="true" CodeFile="VaccinationFeeReport.aspx.cs" Inherits="AA_VaccinationFeeReport" %>

<%@ Register Src="~/Receiptsx/VaccinationFeeReportuc.ascx" TagPrefix="uc1" TagName="VaccinationFeeReportuc" %>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:VaccinationFeeReportuc runat="server" ID="VaccinationFeeReportuc" />
</asp:Content>

