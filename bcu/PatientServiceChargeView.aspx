<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="PatientServiceChargeView.aspx.cs" Inherits="BCU_PatientServiceChargeView" %>

<%@ Register Src="~/includeadm/PatientServiceChargeView.ascx" TagPrefix="uc1" TagName="PatientServiceChargeView" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:PatientServiceChargeView runat="server" ID="PatientServiceChargeView" />
</asp:Content>

