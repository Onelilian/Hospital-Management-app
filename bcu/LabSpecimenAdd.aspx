<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="LabSpecimenAdd.aspx.cs" Inherits="bcu_LabSpecimenAdd" %>

<%@ Register Src="~/includeadm/LabSpecimenAdd.ascx" TagPrefix="uc1" TagName="LabSpecimenAdd" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:LabSpecimenAdd runat="server" id="LabSpecimenAdd" />
</asp:Content>

