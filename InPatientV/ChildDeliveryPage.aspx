<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="ChildDeliveryPage.aspx.cs" Inherits="InPatientV_ChildDeliveryPage" %>

<%@ Register Src="~/InPatient/ChildDeliveryAdd.ascx" TagPrefix="uc1" TagName="ChildDeliveryAdd" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:ChildDeliveryAdd runat="server" id="ChildDeliveryAdd" />
</asp:Content>

