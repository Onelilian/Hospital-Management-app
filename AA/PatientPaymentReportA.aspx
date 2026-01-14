<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="PatientPaymentReportA.aspx.cs" Inherits="Reports_PatientPaymentReportA" %>

<%@ Register Src="~/AAuc/Reporta.ascx" TagPrefix="uc1" TagName="Reporta" %>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
 
    <uc1:Reporta runat="server" id="Reporta" />

</asp:Content>

