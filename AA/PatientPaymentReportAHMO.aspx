<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="PatientPaymentReportAHMO.aspx.cs" Inherits="Reports_PatientPaymentReportAHMO" %>

<%@ Register Src="~/AAuc/Reportahmo.ascx" TagPrefix="uc1" TagName="Reporta" %>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
 
    <uc1:Reporta runat="server" id="Reporta" />

</asp:Content>

