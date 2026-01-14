<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="PatientRegistrationFeeReport.aspx.cs" Inherits="bcu_PatientRegistrationFeeReport" %>

<%@ Register Src="~/AAuc/PatientRegistrationFeeReport.ascx" TagPrefix="uc1" TagName="PatientRegistrationFeeReport" %>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:PatientRegistrationFeeReport runat="server" ID="PatientRegistrationFeeReport" />
</asp:Content>

