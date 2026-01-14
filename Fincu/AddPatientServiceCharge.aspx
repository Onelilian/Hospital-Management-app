<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="AddPatientServiceCharge.aspx.cs" Inherits="BCU_AddPatientServiceCharge" %>

<%@ Register src="~/Fincu/PatientServiceChargeAdd.ascx" TagPrefix="uc1" TagName="PatientServiceChargeAdd" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:PatientServiceChargeAdd runat="server" ID="PatientServiceChargeAdd" />
</asp:Content>

