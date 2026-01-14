<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="OperationNoteReport.aspx.cs" Inherits="bcu_OperationNoteReport" %>

<%@ Register Src="~/includeadm/OperationNotesReportuc.ascx" TagPrefix="uc1" TagName="OperationNotesReportuc" %>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:OperationNotesReportuc runat="server" ID="OperationNotesReportuc" />
</asp:Content>