<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="LaboratoryTestResult.aspx.cs" Inherits="Aadm_LaboratoryTest" %>

<%@ Register Src="~/includeadm/LaboratoryTest.ascx" TagPrefix="uc1" TagName="LaboratoryTest" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:LaboratoryTest runat="server" ID="LaboratoryTest" />
</asp:Content>

