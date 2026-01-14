<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="LabrequestTest.aspx.cs" Inherits="scu_LabrequestTest" %>

<%@ Register src="~/includeadm/labrequesttest.ascx" tagname="labrequesttest" tagprefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:labrequesttest ID="labrequesttest1" runat="server" />
</asp:Content>

