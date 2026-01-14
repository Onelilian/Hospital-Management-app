<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="ItemView.aspx.cs" Inherits="includeadm_ItemView" %>

<%@ Register Src="~/includeadm/ItemViewuc.ascx" TagPrefix="uc1" TagName="ItemViewuc" %>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:ItemViewuc runat="server" ID="ItemViewuc" />
</asp:Content>

