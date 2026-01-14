<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="BookAppointView.aspx.cs" Inherits="bcu_BookAppointView" %>

<%@ Register Src="~/includeadm/BookAppointViewuc.ascx" TagPrefix="uc1" TagName="BookAppointViewuc" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:BookAppointViewuc runat="server" ID="BookAppointViewuc" />
</asp:Content>

