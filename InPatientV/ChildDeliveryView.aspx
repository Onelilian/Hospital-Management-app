<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="ChildDeliveryView.aspx.cs" Inherits="InPatientV_ChildDeliveryView" %>

<%@ Register Src="~/InPatient/ChildDeliveryListAdd.ascx" TagPrefix="uc1" TagName="ChildDeliveryListAdd" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:ChildDeliveryListAdd runat="server" ID="ChildDeliveryListAdd" />
</asp:Content>

