<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="FluidTypeView.aspx.cs" Inherits="bcu_FluidTypeView" %>

<%@ Register Src="~/includeadm/FluidTypeViewuc.ascx" TagPrefix="uc1" TagName="FluidTypeViewuc" %>



<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:FluidTypeViewuc runat="server" ID="FluidTypeViewuc" />
</asp:Content>

