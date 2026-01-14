<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="SchemeCatAdd.aspx.cs" Inherits="bcu_SchemeCatAdd" %>

<%@ Register src="../includeadm/SchemeCatAdd.ascx" tagname="SchemeCatAdd" tagprefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:SchemeCatAdd ID="SchemeCatAdd1" runat="server" />
</asp:Content>

