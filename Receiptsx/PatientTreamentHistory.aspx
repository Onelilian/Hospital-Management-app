<%@ Page Title="" Language="C#" MasterPageFile="~/Fin.master" AutoEventWireup="true" CodeFile="PatientTreamentHistory.aspx.cs" Inherits="Reports_PatientTreamentHistory" %>

<%@ Register Src="~/Receiptsx/PatientTreamentHistoryuc.ascx" TagPrefix="uc1" TagName="PatientTreamentHistoryuc" %>



<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:PatientTreamentHistoryuc runat="server" ID="PatientTreamentHistoryuc" />
</asp:Content>

