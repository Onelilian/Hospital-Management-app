<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="AddPatient.aspx.cs" Inherits="bcu_AddPatient" %>

<%@ Register Src="~/includeadm/PatientNewPage.ascx" TagPrefix="uc1" TagName="patientAdd" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:patientAdd runat="server" ID="patientAdd" />
</asp:Content>

