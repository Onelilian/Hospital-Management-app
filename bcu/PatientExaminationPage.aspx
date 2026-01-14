<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="PatientExaminationPage.aspx.cs" Inherits="bcu_PatientExaminationPage" %>

<%@ Register src="../includeadm/PatientExaminationPage.ascx" tagname="PatientExaminationPage" tagprefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:PatientExaminationPage ID="PatientExaminationPage1" runat="server" />
</asp:Content>

