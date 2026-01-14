<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="ClearanceView.aspx.cs" Inherits="bcu_ClearanceView" %>

<%@ Register Src="~/includeadm/ClearanceViewuc.ascx" TagPrefix="uc1" TagName="ClearanceViewuc" %>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:ClearanceViewuc runat="server" ID="ClearanceViewuc" />
</asp:Content>

