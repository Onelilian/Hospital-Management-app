<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="WardRoomView.aspx.cs" Inherits="InPatientV_WardRoomView" %>

<%@ Register Src="~/InPatient/WardRoomAddUC.ascx" TagPrefix="uc1" TagName="WardRoomAddUC" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:WardRoomAddUC runat="server" ID="WardRoomAddUC" />
</asp:Content>

