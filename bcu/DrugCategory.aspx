<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="DrugCategory.aspx.cs" Inherits="bcu_DrugCategory" %>

<%@ Register Src="~/includeadm/DrugCategoryAdd.ascx" TagPrefix="uc1" TagName="DrugCategoryAdd" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:DrugCategoryAdd runat="server" id="DrugCategoryAdd" />
</asp:Content>

