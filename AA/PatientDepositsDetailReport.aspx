<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="PatientDepositsDetailReport.aspx.cs" Inherits="Fincu_PatientDepositsDetailReport" %>

<%@ Register Src="~/AAuc/PatientDepositsDetails.ascx" TagPrefix="uc1" TagName="PatientDepositsDetails" %>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:PatientDepositsDetails runat="server" ID="PatientDepositsDetails" />
</asp:Content>

