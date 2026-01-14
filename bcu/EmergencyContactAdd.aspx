<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="EmergencyContactAdd.aspx.cs" Inherits="bcu_EmergencyContactAdd" %>

<%@ Register Src="~/includeadm/EmergencyContactAdduc.ascx" TagPrefix="uc1" TagName="EmergencyContactAdduc" %>




<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:EmergencyContactAdduc runat="server" ID="EmergencyContactAdduc" />
</asp:Content>

