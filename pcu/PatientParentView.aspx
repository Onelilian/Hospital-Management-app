<%@ Page Title="" Language="C#" MasterPageFile="~/Pat.master" AutoEventWireup="true" CodeFile="PatientParentView.aspx.cs" Inherits="pcu_PatientParentView" %>

<%@ Register Src="~/pcu/PatientParentView.ascx" TagPrefix="uc1" TagName="PatientParentView" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:PatientParentView runat="server" ID="PatientParentView" />
</asp:Content>

