<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="PatientAdmissionAdd.aspx.cs" Inherits="bcu_PatientAdmissionAdd" %>

<%@ Register Src="~/includeadm/PatientAdmissionAdduc.ascx" TagPrefix="uc1" TagName="PatientAdmissionAdduc" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:PatientAdmissionAdduc runat="server" ID="PatientAdmissionAdduc" />
</asp:Content>

