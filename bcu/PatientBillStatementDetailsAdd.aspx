<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="PatientBillStatementDetailsAdd.aspx.cs" Inherits="bcu_PatientBillStatementDetailsAdd" %>

<%@ Register Src="~/includeadm/PatientBillStatementDetailsAdd.ascx" TagPrefix="uc1" TagName="PatientBillStatementDetailsAdd" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:PatientBillStatementDetailsAdd runat="server" ID="PatientBillStatementDetailsAdd" />
</asp:Content>

