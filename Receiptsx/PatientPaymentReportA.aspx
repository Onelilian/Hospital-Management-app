<%@ Page Title="" Language="C#" MasterPageFile="~/Fin.master" AutoEventWireup="true" CodeFile="PatientPaymentReportA.aspx.cs" Inherits="Reports_PatientPaymentReportA" %>

<%@ Register Src="~/Receiptsx/Reporta.ascx" TagPrefix="uc1" TagName="Reporta" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
       

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
 
    <uc1:Reporta runat="server" id="Reporta" />

</asp:Content>

