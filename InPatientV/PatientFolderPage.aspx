<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="PatientFolderPage.aspx.cs" Inherits="InPatientV_PatientFolderPage" %>

<%@ Register Src="~/InPatient/PatientFolderAdd.ascx" TagPrefix="uc1" TagName="PatientFolderAdd" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:PatientFolderAdd runat="server" ID="PatientFolderAdd" />
</asp:Content>

