<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="MedicalDirectorP.aspx.cs" Inherits="bcu_DoctorPage" MaintainScrollPositionOnPostback="true" %>

<%@ Register src="../includeadm/DoctorPage.ascx" tagname="DoctorPage" tagprefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:DoctorPage ID="DoctorPage1" runat="server" />
</asp:Content>

