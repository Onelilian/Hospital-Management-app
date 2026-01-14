<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="DailyShiftClosingReport.aspx.cs" Inherits="bcu_DailyShiftClosingReport" %>

<%@ Register Src="~/includeadm/NewsLetteruc.ascx" TagPrefix="uc1" TagName="NewsLetteruc" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:NewsLetteruc runat="server" ID="NewsLetteruc" />
</asp:Content>

