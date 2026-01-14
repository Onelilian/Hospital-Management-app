<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="DischargePage.aspx.cs" Inherits="InPatientV_DischargePage" %>

<%@ Register Src="~/InPatient/DischargeAddUC.ascx" TagPrefix="uc1" TagName="DischargeAddUC" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:DischargeAddUC runat="server" ID="DischargeAddUC" />
</asp:Content>

