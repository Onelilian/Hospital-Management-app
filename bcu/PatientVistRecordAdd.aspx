<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="PatientVistRecordAdd.aspx.cs" Inherits="bcu_PatientVistRecordAdd" %>

<%@ Register Src="~/includeadm/PatientVistRecordAdd.ascx" TagPrefix="uc1" TagName="PatientVistRecordAdd" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:PatientVistRecordAdd runat="server" ID="PatientVistRecordAdd" />
</asp:Content>

