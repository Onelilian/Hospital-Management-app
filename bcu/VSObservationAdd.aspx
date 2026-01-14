<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="VSObservationAdd.aspx.cs" Inherits="bcu_VSObservationAdd" %>

<%@ Register Src="~/includeadm/VSObservationAdd.ascx" TagPrefix="uc1" TagName="VSObservationAdd" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:VSObservationAdd runat="server" ID="VSObservationAdd" />
</asp:Content>

