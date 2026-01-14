<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="AddPatientParent.aspx.cs" Inherits="BCU_AddPatientParent" %>

<%@ Register Src="~/includeadm/PatientParentAdd.ascx" TagPrefix="uc1" TagName="PatientParentAdd" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:PatientParentAdd runat="server" id="PatientParentAdd" />
</asp:Content>

