<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="BookAppointView.aspx.cs" Inherits="bcu_BookAppointView" %>

<%@ Register src="~/HMOStaff/BookAppointView.ascx" TagPrefix="uc1" TagName="BookAppointView" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:BookAppointView runat="server" ID="BookAppointView" />
</asp:Content>

