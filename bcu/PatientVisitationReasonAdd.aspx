<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="PatientVisitationReasonAdd.aspx.cs" Inherits="bcu_PatientVisitationReasonAdd" %>

<%@ Register Src="~/includeadm/FrontDeskPatientAdd.ascx" TagPrefix="uc1" TagName="FrontDeskPatientAdd" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:FrontDeskPatientAdd runat="server" ID="FrontDeskPatientAdd" />
</asp:Content>

