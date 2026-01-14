<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="BillTypeView.aspx.cs" Inherits="includeadm_BillTypeView" %>

<%@ Register src="~/Fincu/BillTypeView.ascx" TagPrefix="uc1" TagName="BillTypeView" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:BillTypeView runat="server" ID="BillTypeView" />
</asp:Content>

