<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="AddWorkHours.aspx.cs" Inherits="bcu_AddWorkHours" %>

<%@ Register src="../includeadm/WorkHourAdd.ascx" tagname="WorkHourAdd" tagprefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:WorkHourAdd ID="WorkHourAdd1" runat="server" />
</asp:Content>

