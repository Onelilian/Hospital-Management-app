<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="RequisitionView.aspx.cs" Inherits="bcu_RequisitionView" %>

<%@ Register Src="~/includeadm/RequisitionView.ascx" TagPrefix="uc1" TagName="RequisitionView" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:RequisitionView runat="server" ID="RequisitionView" />
</asp:Content>

