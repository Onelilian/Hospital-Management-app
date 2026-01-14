<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="AuditTrailRecords - Copy.aspx.cs" Inherits="bcu_AuditTrailRecords" %>

<%@ Register Src="~/includeadm/AuditTrailRecordsuc.ascx" TagPrefix="uc1" TagName="AuditTrailRecordsuc" %>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:AuditTrailRecordsuc runat="server" ID="AuditTrailRecordsuc" />
</asp:Content>

