<%@ Page Title="" Language="C#" MasterPageFile="~/Pat.master" AutoEventWireup="true" CodeFile="PatientBillStatementDetailsView.aspx.cs" Inherits="pcu_PatientBillStatementDetailsView" %>

<%@ Register Src="~/pcu/PatientBillStatementDetailsView.ascx" TagPrefix="uc1" TagName="PatientBillStatementDetailsView" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:PatientBillStatementDetailsView runat="server" ID="PatientBillStatementDetailsView" />
</asp:Content>

