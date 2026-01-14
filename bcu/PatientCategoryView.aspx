<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="PatientCategoryView.aspx.cs" Inherits="bcu_PatientCategoryView" %>

<%@ Register Src="~/includeadm/PatientCategoryView.ascx" TagPrefix="uc1" TagName="PatientCategoryView" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:PatientCategoryView runat="server" id="PatientCategoryView" />
</asp:Content>

