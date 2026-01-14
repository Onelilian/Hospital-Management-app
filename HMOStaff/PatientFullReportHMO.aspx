<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="PatientFullReportHMO.aspx.cs" Inherits="Reports_PatientFullReportHMO" %>

<%@ Register Src="~/HMOStaff/PatientFullReportHMO.ascx" TagPrefix="uc1" TagName="PatientFullReportHMO" %>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:PatientFullReportHMO runat="server" ID="PatientFullReportHMO" />
</asp:Content>

