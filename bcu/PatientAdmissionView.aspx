<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="PatientAdmissionView.aspx.cs" Inherits="bcu_PatientAdmissionView" %>

<%@ Register Src="~/includeadm/PatientAdmissionViewuc.ascx" TagPrefix="uc1" TagName="PatientAdmissionViewuc" %>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:PatientAdmissionViewuc runat="server" ID="PatientAdmissionViewuc" />
</asp:Content>