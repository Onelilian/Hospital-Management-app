<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="NurseDailyShiftClosingReport.aspx.cs" Inherits="bcu_NurseDailyShiftClosingReport" %>

<%@ Register Src="~/includeadm/NurseShiftClosingReportuc.ascx" TagPrefix="uc1" TagName="NurseShiftClosingReportuc" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:NurseShiftClosingReportuc runat="server" ID="NurseShiftClosingReportuc" />
</asp:Content>

