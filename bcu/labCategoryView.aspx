<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="labCategoryView.aspx.cs" Inherits="bcu_labCategoryView" %>

<%@ Register Src="~/includeadm/labCategoryView.ascx" TagPrefix="uc1" TagName="labCategoryView" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:labCategoryView runat="server" ID="labCategoryView" />
</asp:Content>

