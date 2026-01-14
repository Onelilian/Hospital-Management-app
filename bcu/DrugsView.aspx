<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="DrugsView.aspx.cs" Inherits="bcu_DrugsView" %>

<%@ Register Src="~/includeadm/DrugsViewuc.ascx" TagPrefix="uc1" TagName="DrugsViewuc" %>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:DrugsViewuc runat="server" ID="DrugsViewuc" />
</asp:Content>

