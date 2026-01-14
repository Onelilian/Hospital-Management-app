<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="ClearanceAdd.aspx.cs" Inherits="bcu_ClearanceAdd" %>

<%@ Register Src="~/includeadm/ClearanceAdduc.ascx" TagPrefix="uc1" TagName="ClearanceAdduc" %>



<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:ClearanceAdduc runat="server" ID="ClearanceAdduc" />
</asp:Content>

