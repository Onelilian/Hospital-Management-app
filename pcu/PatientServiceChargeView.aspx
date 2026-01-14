<%@ Page Title="" Language="C#" MasterPageFile="~/Pat.master" AutoEventWireup="true" CodeFile="PatientServiceChargeView.aspx.cs" Inherits="pcu_PatientServiceChargeView" %>

<%@ Register Src="~/pcu/PatientServiceChargeView.ascx" TagPrefix="uc1" TagName="PatientServiceChargeView" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:PatientServiceChargeView runat="server" id="PatientServiceChargeView" />
</asp:Content>

