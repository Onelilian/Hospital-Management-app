<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="BillingTypeAdd.aspx.cs" Inherits="includeadm_BillingTypeAdd" %>

<%@ Register Src="~/includeadm/BillingTypeAdduc.ascx" TagPrefix="uc1" TagName="BillingTypeAdduc" %>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:BillingTypeAdduc runat="server" ID="BillingTypeAdduc" />
</asp:Content>

