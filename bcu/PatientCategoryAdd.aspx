<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="PatientCategoryAdd.aspx.cs" Inherits="bcu_PatientCategoryAdd" %>

<%@ Register Src="~/includeadm/PatientCategoryAdd.ascx" TagPrefix="uc1" TagName="PatientCategoryAdd" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:PatientCategoryAdd runat="server" ID="PatientCategoryAdd" />
</asp:Content>

