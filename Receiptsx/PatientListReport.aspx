<%@ Page Title="" Language="C#" MasterPageFile="~/Fin.master" AutoEventWireup="true" CodeFile="PatientListReport.aspx.cs" Inherits="Reports_PatientListReport" %>

<%@ Register Src="~/Receiptsx/PatientListReport.ascx" TagPrefix="uc1" TagName="PatientListReport" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:PatientListReport runat="server" ID="PatientListReport" />
</asp:Content>

