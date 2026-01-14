<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="pschange.aspx.cs" Inherits="bcu_pschange" %>

<%@ Register Src="~/includeadm/pschangeuc.ascx" TagPrefix="uc1" TagName="pschange" %>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:pschange runat="server" ID="pschange" />
</asp:Content>

