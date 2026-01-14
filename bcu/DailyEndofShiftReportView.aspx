<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="DailyEndofShiftReportView.aspx.cs" Inherits="bcu_DailyEndofShiftReportView" %>

<%@ Register Src="~/includeadm/NewsletterViewuc.ascx" TagPrefix="uc1" TagName="NewsletterViewuc" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:NewsletterViewuc runat="server" ID="NewsletterViewuc" />
</asp:Content>

