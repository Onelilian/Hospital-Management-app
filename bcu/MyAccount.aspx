<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="MyAccount.aspx.cs" Inherits="MyAccount" %>

<%@ Register Src="~/includeadm/MyAccountuc.ascx" TagPrefix="uc1" TagName="MyAccountuc" %>



<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:MyAccountuc runat="server" ID="MyAccountuc" />
</asp:Content>

