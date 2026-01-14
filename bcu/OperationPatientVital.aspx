<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="OperationPatientVital.aspx.cs" Inherits="bcu_OperationPatientVital" %>

<%@ Register Src="~/includeadm/OperationPatientVitaluc.ascx" TagPrefix="uc1" TagName="OperationPatientVitaluc" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:OperationPatientVitaluc runat="server" id="OperationPatientVitaluc" />
</asp:Content>

