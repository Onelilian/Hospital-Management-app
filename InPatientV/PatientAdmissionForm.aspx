<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="PatientAdmissionForm.aspx.cs" Inherits="InPatientV_PatientAdmissionForm" %>

<%@ Register Src="~/InPatient/PatientAdmissionAdduc.ascx" TagPrefix="uc1" TagName="PatientAdmissionAdduc" %>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:PatientAdmissionAdduc runat="server" id="PatientAdmissionAdduc" />
</asp:Content>