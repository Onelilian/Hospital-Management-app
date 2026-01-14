<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="WardCategoryView.aspx.cs" Inherits="InPatientV_WardCategoryView" %>

<%@ Register Src="~/InPatient/WardCategoryAddUC.ascx" TagPrefix="uc1" TagName="WardCategoryAddUC" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:WardCategoryAddUC runat="server" ID="WardCategoryAddUC" />
</asp:Content>

