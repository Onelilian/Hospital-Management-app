<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="ProcedureView.aspx.cs" Inherits="InPatientV_ProcedureView" %>

<%@ Register Src="~/InPatient/ProcedureAdd.ascx" TagPrefix="uc1" TagName="ProcedureAdd" %>



<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:ProcedureAdd runat="server" ID="ProcedureAdd" />
</asp:Content>

