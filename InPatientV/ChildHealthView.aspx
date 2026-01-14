<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="ChildHealthView.aspx.cs" Inherits="InPatientV_ChildHealthView" %>

<%@ Register Src="~/InPatient/ChildHealthVIewUC.ascx" TagPrefix="uc1" TagName="ChildHealthVIewUC" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:ChildHealthVIewUC runat="server" ID="ChildHealthVIewUC" />
</asp:Content>

