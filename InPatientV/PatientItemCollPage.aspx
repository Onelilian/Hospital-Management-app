<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="PatientItemCollPage.aspx.cs" Inherits="InPatientV_PatientItemCollPage" %>

<%@ Register Src="~/InPatient/PatientCollection.ascx" TagPrefix="uc1" TagName="PatientCollection" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:PatientCollection runat="server" id="PatientCollection" />
</asp:Content>

