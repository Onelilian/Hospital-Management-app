<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="RequisitionAdd.aspx.cs" Inherits="bcu_RequisitionAdd" %>

<%@ Register Src="~/includeadm/RequisitionAdd.ascx" TagPrefix="uc1" TagName="RequisitionAdd" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:RequisitionAdd runat="server" ID="RequisitionAdd" />
</asp:Content>

