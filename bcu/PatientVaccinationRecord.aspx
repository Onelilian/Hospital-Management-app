<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="PatientVaccinationRecord.aspx.cs" Inherits="bcu_PatientVaccinationRecord" %>

<%@ Register Src="~/includeadm/PatientVaccinationAdd.ascx" TagPrefix="uc1" TagName="PatientVaccinationAdd" %>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:PatientVaccinationAdd runat="server" ID="PatientVaccinationAdd" />
</asp:Content>

