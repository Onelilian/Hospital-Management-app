<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="LabtestRequestView.aspx.cs" Inherits="scu_LabtestRequestView" %>

<%@ Register Src="~/includeadm/labrequestView.ascx" TagPrefix="uc1" TagName="labrequestView" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:labrequestView runat="server" ID="labrequestView" />
</asp:Content>

