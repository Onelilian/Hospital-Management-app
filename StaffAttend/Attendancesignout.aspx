<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="Attendancesignout.aspx.cs" Inherits="Aadm_Attendancesignout" %>

<%@ Register src="Attendancesignout.ascx" tagname="Attendancesignout" tagprefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:Attendancesignout ID="Attendancesignout1" runat="server" />
</asp:Content>

