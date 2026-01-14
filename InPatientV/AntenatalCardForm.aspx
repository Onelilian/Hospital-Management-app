<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="AntenatalCardForm.aspx.cs" Inherits="InPatientV_AntenatalCardForm" %>

<%@ Register Src="~/InPatient/AntenatalCardFormuc.ascx" TagPrefix="uc1" TagName="AntenatalCardFormuc" %>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:AntenatalCardFormuc runat="server" ID="AntenatalCardFormuc1" />
</asp:Content>