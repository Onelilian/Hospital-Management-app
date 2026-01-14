<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="LabView.aspx.cs" Inherits="bcu_LabView" %>

<%@ Register Src="~/includeadm/LabView.ascx" TagPrefix="uc1" TagName="LabView" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:LabView runat="server" id="LabView" />
</asp:Content>

