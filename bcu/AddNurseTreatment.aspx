<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="AddNurseTreatment.aspx.cs" Inherits="bcu_AddNurseTreatment" %>

<%@ Register src="../includeadm/NurseTreatmentAdd.ascx" tagname="NurseTreatmentAdd" tagprefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:NurseTreatmentAdd ID="NurseTreatmentAdd1" runat="server" />
</asp:Content>

