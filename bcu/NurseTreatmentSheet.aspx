<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="NurseTreatmentSheet.aspx.cs" Inherits="bcu_NurseTreatmentSheet" %>

<%@ Register Src="~/includeadm/NurseTreatmentSheetuc.ascx" TagPrefix="uc1" TagName="NurseTreatmentSheetuc" %>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:NurseTreatmentSheetuc runat="server" ID="NurseTreatmentSheetuc" />
</asp:Content>