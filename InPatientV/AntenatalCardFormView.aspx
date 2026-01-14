<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="AntenatalCardFormView.aspx.cs" Inherits="InPatientV_AntenatalCardFormView" %>

<%@ Register Src="~/InPatient/AntenatalCardFormViewuc.ascx" TagPrefix="uc1" TagName="AntenatalCardFormViewuc" %>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:AntenatalCardFormViewuc runat="server" ID="AntenatalCardFormViewuc" />
</asp:Content>

