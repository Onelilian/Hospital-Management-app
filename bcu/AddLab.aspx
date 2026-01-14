<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="AddLab.aspx.cs" Inherits="BCU_AddLabName" %>

<%@ Register Src="~/includeadm/LabAdd.ascx" TagPrefix="uc1" TagName="LabAdd" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:LabAdd runat="server" ID="LabAdd" />
</asp:Content>

