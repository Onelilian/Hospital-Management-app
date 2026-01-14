<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="treatmentadd.aspx.cs" Inherits="bcu_treatmentadd" %>

<%@ Register Src="~/includeadm/treatmentadd.ascx" TagPrefix="uc1" TagName="treatmentadd" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:treatmentadd runat="server" ID="treatmentadd" />
</asp:Content>

