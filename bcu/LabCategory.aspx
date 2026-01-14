<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="LabCategory.aspx.cs" Inherits="bcu_LabCategory" %>

<%@ Register src="../includeadm/labCategory.ascx" tagname="labCategory" tagprefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:labCategory ID="labCategory1" runat="server" />
</asp:Content>

