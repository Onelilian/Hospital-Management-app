<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="PatientVaccinationsView.aspx.cs" Inherits="bcu_PatientVaccinationsView" %>

<%@ Register Src="~/includeadm/PatientVaccinationview.ascx" TagPrefix="uc1" TagName="PatientVaccinationview" %>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:PatientVaccinationview runat="server" ID="PatientVaccinationview" />
</asp:Content>

