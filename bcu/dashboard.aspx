<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="dashboard.aspx.cs" Inherits="adm_dashboard" %>

<%@ Register Src="~/includeadm/SearchPatient.ascx" TagPrefix="uc1" TagName="SearchPatient" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:SearchPatient runat="server" ID="SearchPatient" />
</asp:Content>

