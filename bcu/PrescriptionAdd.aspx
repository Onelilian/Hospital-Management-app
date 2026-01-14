<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="PrescriptionAdd.aspx.cs" Inherits="Bcu_PrescriptionAdd" %>

<%@ Register Src="~/includeadm/PrescriptionAdd.ascx" TagPrefix="uc1" TagName="PrescriptionAdd" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:PrescriptionAdd runat="server" id="PrescriptionAdd" />
</asp:Content>

