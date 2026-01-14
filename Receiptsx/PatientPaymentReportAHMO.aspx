<%@ Page Title="" Language="C#" MasterPageFile="~/Fin.master" AutoEventWireup="true" CodeFile="PatientPaymentReportAHMO.aspx.cs" Inherits="Reports_PatientPaymentReportAHMO" %>

<%@ Register Src="~/Receiptsx/Reportahmo.ascx" TagPrefix="uc1" TagName="Reporta" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
       

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
 
    <uc1:Reporta runat="server" id="Reporta" />

</asp:Content>

