<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="PatientAdmissionDeposit.aspx.cs" Inherits="Fincu_PatientAdmissionDeposit" %>

<%@ Register Src="~/Fincu/PatientAdmissionDeposit.ascx" TagPrefix="uc1" TagName="PatientAdmissionDeposit" %>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:PatientAdmissionDeposit runat="server" ID="PatientAdmissionDeposit" />
</asp:Content>

