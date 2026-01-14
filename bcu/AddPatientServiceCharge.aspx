<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="AddPatientServiceCharge.aspx.cs" Inherits="BCU_AddPatientServiceCharge" %>

<%@ Register Src="~/includeadm/PatientServiceChargeAdduc.ascx" TagPrefix="uc1" TagName="PatientServiceChargeAdduc" %>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:PatientServiceChargeAdduc runat="server" ID="PatientServiceChargeAdduc" />
 
</asp:Content>

