<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="AddPatientHistory.aspx.cs" Inherits="BCU_AddPatientHistory" %>

<%@ Register Src="~/includeadm/PatientHistoryAdd.ascx" TagPrefix="uc1" TagName="PatientHistoryAdd" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:PatientHistoryAdd runat="server" ID="PatientHistoryAdd" />
</asp:Content>

