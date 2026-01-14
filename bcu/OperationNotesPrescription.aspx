<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="OperationNotesPrescription.aspx.cs" Inherits="bcu_OperationNotesPrescription" %>

<%@ Register Src="~/includeadm/OperationNotesPrescriptionuc.ascx" TagPrefix="uc1" TagName="OperationNotesPrescriptionuc" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:OperationNotesPrescriptionuc runat="server" ID="OperationNotesPrescriptionuc" />
</asp:Content>

