<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="OperationInOutPutReport.aspx.cs" Inherits="bcu_OperationInOutPutReport" %>

<%@ Register Src="~/includeadm/OperationInOutPutReportuc.ascx" TagPrefix="uc1" TagName="OperationInOutPutReportuc" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:OperationInOutPutReportuc runat="server" id="OperationInOutPutReportuc" />
</asp:Content>

