<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="PatientTypeAdd.aspx.cs" Inherits="bcu_PatientTypeAdd" %>

<%@ Register src="../includeadm/PatientTypeAdd.ascx" tagname="PatientTypeAdd" tagprefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:PatientTypeAdd ID="PatientTypeAdd1" runat="server" />
</asp:Content>

