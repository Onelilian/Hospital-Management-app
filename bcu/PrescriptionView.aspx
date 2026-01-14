<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="PrescriptionView.aspx.cs" Inherits="BCU_PrescriptionView" %>

<%@ Register Src="~/includeadm/PrescriptionView.ascx" TagPrefix="uc1" TagName="PrescriptionView" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:PrescriptionView runat="server" id="PrescriptionView" />
</asp:Content>

