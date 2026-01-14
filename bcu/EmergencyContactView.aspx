<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="EmergencyContactView.aspx.cs" Inherits="bcu_EmergencyContactView" %>

<%@ Register Src="~/includeadm/EmergecyContactViewuc.ascx" TagPrefix="uc1" TagName="EmergecyContactViewuc" %>




<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:EmergecyContactViewuc runat="server" ID="EmergecyContactViewuc" />
</asp:Content>

