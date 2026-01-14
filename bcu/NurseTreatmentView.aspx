<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="NurseTreatmentView.aspx.cs" Inherits="bcu_NurseTreatmentView" %>

<%@ Register Src="~/includeadm/NurseTreatmentView.ascx" TagPrefix="uc1" TagName="NurseTreatmentView" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:NurseTreatmentView runat="server" ID="NurseTreatmentView" />
</asp:Content>

