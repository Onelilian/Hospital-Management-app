<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="LabTestAdd.aspx.cs" Inherits="bcu_LabTestAdd" %>

<%@ Register Src="~/includeadm/LabTestNameAdd.ascx" TagPrefix="uc1" TagName="LabTestNameAdd" %>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:LabTestNameAdd runat="server" ID="LabTestNameAdd" />
</asp:Content>