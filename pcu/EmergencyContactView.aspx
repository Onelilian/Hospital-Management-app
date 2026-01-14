<%@ Page Title="" Language="C#" MasterPageFile="~/Pat.master" AutoEventWireup="true" CodeFile="EmergencyContactView.aspx.cs" Inherits="pcu_EmergencyContactView" %>

<%@ Register Src="~/pcu/EmergecyContactView.ascx" TagPrefix="uc1" TagName="EmergecyContactView" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:EmergecyContactView runat="server" ID="EmergecyContactView" />
</asp:Content>

