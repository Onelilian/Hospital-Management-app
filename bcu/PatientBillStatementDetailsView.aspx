<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="PatientBillStatementDetailsView.aspx.cs" Inherits="bcu_PatientBillStatementDetailsView" %>

<%@ Register Src="~/includeadm/PatientBillStatementDetailsView.ascx" TagPrefix="uc1" TagName="PatientBillStatementDetailsView" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:PatientBillStatementDetailsView runat="server" id="PatientBillStatementDetailsView" />
</asp:Content>

