<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="HMOView.aspx.cs" Inherits="bcu_HMOView" %>

<%@ Register Src="~/includeadm/HMOViewuc.ascx" TagPrefix="uc1" TagName="HMOViewuc" %>



<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:HMOViewuc runat="server" ID="HMOViewuc" />
</asp:Content>

