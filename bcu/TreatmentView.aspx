<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="TreatmentView.aspx.cs" Inherits="bcu_TreatmentView" %>

<%@ Register src="../includeadm/treatmentView.ascx" tagname="treatmentView" tagprefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:treatmentView ID="treatmentView1" runat="server" />
</asp:Content>

