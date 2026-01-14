<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="BillTypeView.aspx.cs" Inherits="includeadm_BillTypeView" %>

<%@ Register Src="~/includeadm/BillTypeViewuc.ascx" TagPrefix="uc1" TagName="BillTypeViewuc" %>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:BillTypeViewuc runat="server" ID="BillTypeViewuc" />
</asp:Content>

