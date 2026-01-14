<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="LabTestNamesView.aspx.cs" Inherits="bcu_LabTestNamesView" %>

<%@ Register Src="~/includeadm/LabTestNamesViewuc.ascx" TagPrefix="uc1" TagName="LabTestNamesViewuc" %>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:LabTestNamesViewuc runat="server" ID="LabTestNamesViewuc" />
</asp:Content>

