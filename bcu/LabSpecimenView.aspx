<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="LabSpecimenView.aspx.cs" Inherits="bcu_LabSpecimenView" %>

<%@ Register Src="~/includeadm/LabSpecimenView.ascx" TagPrefix="uc1" TagName="LabSpecimenView" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:LabSpecimenView runat="server" ID="LabSpecimenView" />
</asp:Content>

