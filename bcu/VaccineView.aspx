<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="VaccineView.aspx.cs" Inherits="bcu_VaccineView" %>

<%@ Register Src="~/includeadm/VaccineViewuc.ascx" TagPrefix="uc1" TagName="VaccineViewuc" %>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:VaccineViewuc runat="server" ID="VaccineViewuc" />
</asp:Content>

