<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="Attendancemark.aspx.cs" Inherits="Aadm_Attendancemark" %>





<%@ Register Src="Attendancemark.ascx" TagName="Attendancemark" TagPrefix="uc1" %>





<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">



    <uc1:Attendancemark ID="Attendancemark1" runat="server" />



</asp:Content>

