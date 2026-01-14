<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="PatientComplainView.aspx.cs" Inherits="bcu_PatientComplainView" %>

<%@ Register src="../includeadm/PatientComplainView.ascx" tagname="PatientComplainView" tagprefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:PatientComplainView ID="PatientComplainView1" runat="server" />
</asp:Content>

