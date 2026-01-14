<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="AddWard.aspx.cs" Inherits="bcu_AddWard" %>

<%@ Register src="../includeadm/WardAdd.ascx" tagname="WardAdd" tagprefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:WardAdd ID="WardAdd1" runat="server" />
</asp:Content>

