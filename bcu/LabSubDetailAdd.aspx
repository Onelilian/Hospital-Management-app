<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="LabSubDetailAdd.aspx.cs" Inherits="bcu_LabSubDetailAdd" %>

<%@ Register Src="~/includeadm/LabSubDetailAdd.ascx" TagPrefix="uc1" TagName="LabSubDetailAdd" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:LabSubDetailAdd runat="server" ID="LabSubDetailAdd" />
</asp:Content>

