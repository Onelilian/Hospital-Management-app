<%@ Page Title="" Language="C#" MasterPageFile="~/Pat.master" AutoEventWireup="true" CodeFile="PatientHistoryView.aspx.cs" Inherits="pcu_PatientHistoryView" %>

<%@ Register Src="~/pcu/PatientHistoryView.ascx" TagPrefix="uc1" TagName="PatientHistoryView" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:PatientHistoryView runat="server" ID="PatientHistoryView" />
</asp:Content>

