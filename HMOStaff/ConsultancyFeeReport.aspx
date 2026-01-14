<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="ConsultancyFeeReport.aspx.cs" Inherits="Reports_ConsultancyFeeReport" %>

<%@ Register Src="~/HMOStaff/ConsultancyFeeReport.ascx" TagPrefix="uc1" TagName="ConsultancyFeeReport" %>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:ConsultancyFeeReport runat="server" ID="ConsultancyFeeReport" />
</asp:Content>

