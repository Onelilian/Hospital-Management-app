<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="AntenatalView.aspx.cs" Inherits="InPatientV_AntenatalView" %>

<%@ Register Src="~/InPatient/AntenatalListAdd.ascx" TagPrefix="uc1" TagName="AntenatalListAdd" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:AntenatalListAdd runat="server" id="AntenatalListAdd" />
</asp:Content>

