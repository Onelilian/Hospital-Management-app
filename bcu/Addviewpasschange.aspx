<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="Addviewpasschange.aspx.cs" Inherits="bcu_Addviewpasschange" %>

<%@ Register Src="~/includeadm/viewpasschange.ascx" TagPrefix="uc1" TagName="viewpasschange" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:viewpasschange runat="server" ID="viewpasschange" />
</asp:Content>

