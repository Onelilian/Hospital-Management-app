<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="AntenatalPage.aspx.cs" Inherits="InPatientV_AntenatalPage" %>

<%@ Register Src="~/InPatient/AntenatalAdd.ascx" TagPrefix="uc1" TagName="AntenatalAdd" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:AntenatalAdd runat="server" ID="AntenatalAdd" />
</asp:Content>

