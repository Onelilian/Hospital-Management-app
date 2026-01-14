<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="ConsentPage.aspx.cs" Inherits="InPatientV_ConsentPage" %>

<%@ Register Src="~/InPatient/ConsentFormAdd.ascx" TagPrefix="uc1" TagName="ConsentFormAdd" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:ConsentFormAdd runat="server" ID="ConsentFormAdd" />
</asp:Content>

