<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="LabBillingInfoAddx.aspx.cs" Inherits="bcu_LabBillingInfoAddx" %>

<%@ Register Src="~/includeadm/LabBillingInfoAdd.ascx" TagPrefix="uc1" TagName="LabBillingInfoAdd" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:LabBillingInfoAdd runat="server" ID="LabBillingInfoAdd" />
</asp:Content>

