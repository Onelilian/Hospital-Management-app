<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="StaffAdd.aspx.cs" Inherits="bcu_StaffAdd" %>

<%@ Register src="../includeadm/staffAdd.ascx" tagname="staffAdd" tagprefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:staffAdd ID="staffAdd1" runat="server" />
</asp:Content>

