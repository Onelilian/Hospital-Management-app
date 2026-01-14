<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="PatientProcedure.aspx.cs" Inherits="bcu_PatientProcedure" %>

<%@ Register Src="~/includeadm/PatientProceureuc.ascx" TagPrefix="uc1" TagName="PatientProceureuc" %>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:PatientProceureuc runat="server" ID="PatientProceureuc" />
</asp:Content>

