<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="ConsultationFeesView.aspx.cs" Inherits="bcu_ConsultationFeesView" %>

<%@ Register Src="~/includeadm/ConsultationFeesViewuc.ascx" TagPrefix="uc1" TagName="ConsultationFeesViewuc" %>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:ConsultationFeesViewuc runat="server" ID="ConsultationFeesViewuc" />
</asp:Content>

