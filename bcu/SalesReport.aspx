<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="SalesReport.aspx.cs" Inherits="Fincu_SalesReport" %>

<%@ Register Src="~/includeadm/SalesReportuc.ascx" TagPrefix="uc1" TagName="SalesReportuc" %>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:SalesReportuc runat="server" ID="SalesReportuc" />
</asp:Content>