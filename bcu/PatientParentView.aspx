<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="PatientParentView.aspx.cs" Inherits="BCU_PatientParentView" %>

<%@ Register Src="~/includeadm/PatientParentView.ascx" TagPrefix="uc1" TagName="PatientParentView" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:PatientParentView runat="server" id="PatientParentView" />
</asp:Content>

