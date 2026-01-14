<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="AddPatientComplain.aspx.cs" Inherits="bcu_AddPatientComplain" %>

<%@ Register src="../includeadm/PatientComplianAdd.ascx" tagname="PatientComplianAdd" tagprefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:PatientComplianAdd ID="PatientComplianAdd1" runat="server" />
</asp:Content>

