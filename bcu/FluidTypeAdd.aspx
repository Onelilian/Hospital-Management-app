<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="FluidTypeAdd.aspx.cs" Inherits="bcu_FluidTypeAdd" %>

<%@ Register Src="~/includeadm/FluidTypeAdduc.ascx" TagPrefix="uc1" TagName="FluidTypeAdduc" %>



<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:FluidTypeAdduc runat="server" ID="FluidTypeAdduc" />
</asp:Content>

