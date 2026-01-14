<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="DrugsAdd.aspx.cs" Inherits="bcu_DrugsAdd" %>

<%@ Register Src="~/includeadm/DrugsAdduc.ascx" TagPrefix="uc1" TagName="DrugsAdduc" %>




<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:DrugsAdduc runat="server" ID="DrugsAdduc" />
</asp:Content>

