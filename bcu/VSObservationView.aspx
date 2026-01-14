<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="VSObservationView.aspx.cs" Inherits="bcu_VSObservationView" %>

<%@ Register Src="~/includeadm/VSObservationView.ascx" TagPrefix="uc1" TagName="VSObservationView" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:VSObservationView runat="server" id="VSObservationView" />
</asp:Content>

