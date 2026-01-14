<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="DrugbCategoryView.aspx.cs" Inherits="bcu_DrugbCategoryView" %>

<%@ Register Src="~/includeadm/DrugCategoryList.ascx" TagPrefix="uc1" TagName="DrugCategoryList" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:DrugCategoryList runat="server" ID="DrugCategoryList" />
</asp:Content>

