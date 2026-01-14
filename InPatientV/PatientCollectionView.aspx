<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="PatientCollectionView.aspx.cs" Inherits="InPatientV_PatientCollectionView" %>

<%@ Register Src="~/InPatient/PatientCollectionListAdd.ascx" TagPrefix="uc1" TagName="PatientCollectionListAdd" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:PatientCollectionListAdd runat="server" ID="PatientCollectionListAdd" />
</asp:Content>

