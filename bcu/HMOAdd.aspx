<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="HMOAdd.aspx.cs" Inherits="bcu_HMOAdd" %>

<%@ Register Src="~/includeadm/HMOAdduc.ascx" TagPrefix="uc1" TagName="HMOAdduc" %>



<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:HMOAdduc runat="server" ID="HMOAdduc" />
</asp:Content>

