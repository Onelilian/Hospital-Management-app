<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="NurseTreatmentDashboard.aspx.cs" Inherits="bcu_NurseTreatmentDashboard" %>

<%@ Register Src="~/includeadm/NurseDashboard.ascx" TagPrefix="uc1" TagName="NurseDashboard" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:NurseDashboard runat="server" ID="NurseDashboard" />
</asp:Content>

