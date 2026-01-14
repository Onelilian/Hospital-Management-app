<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="PrescriptionsPending.aspx.cs" Inherits="bcu_PrescriptionsPending" %>

<%@ Register Src="~/includeadm/PrescriptionsPendinguc.ascx" TagPrefix="uc1" TagName="PrescriptionsPendinguc" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:PrescriptionsPendinguc runat="server" ID="PrescriptionsPendinguc" />
</asp:Content>

