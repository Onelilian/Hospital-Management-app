<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="PatientVistRecordView.aspx.cs" Inherits="bcu_PatientVistRecordView" %>

<%@ Register Src="~/includeadm/PatientVistRecordView.ascx" TagPrefix="uc1" TagName="PatientVistRecordView" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:PatientVistRecordView runat="server" ID="PatientVistRecordView" />
</asp:Content>

