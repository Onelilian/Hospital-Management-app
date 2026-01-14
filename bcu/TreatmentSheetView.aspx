<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="TreatmentSheetView.aspx.cs" Inherits="bcu_TreatmentSheetView" %>

<%@ Register Src="~/includeadm/NurseTreatmentSheetViewuc.ascx" TagPrefix="uc1" TagName="NurseTreatmentSheetViewuc" %>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:NurseTreatmentSheetViewuc runat="server" ID="NurseTreatmentSheetViewuc" />
</asp:Content>