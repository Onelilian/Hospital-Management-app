<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="ViewWard.aspx.cs" Inherits="bcu_ViewWard" %>

<%@ Register src="../includeadm/WardView.ascx" tagname="WardView" tagprefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:WardView ID="WardView1" runat="server" />
</asp:Content>

