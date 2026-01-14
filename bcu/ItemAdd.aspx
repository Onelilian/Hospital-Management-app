<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="ItemAdd.aspx.cs" Inherits="bcu_ItemAdd" %>

<%@ Register Src="~/includeadm/ItemAdduc.ascx" TagPrefix="uc1" TagName="ItemAdduc" %>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:ItemAdduc runat="server" ID="ItemAdduc" />
</asp:Content>

