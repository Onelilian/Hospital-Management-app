<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="LabResult.aspx.cs" Inherits="Aadm_LabResult" %>

<%@ Register Src="~/includeadm/LabResult.ascx" TagPrefix="uc1" TagName="LabResult" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:LabResult runat="server" id="LabResult" />
</asp:Content>

