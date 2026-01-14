<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="FluidIntakeChartAdd.aspx.cs" Inherits="bcu_FluidIntakeChartAdd" %>

<%@ Register Src="~/includeadm/FluidIntakeChartAdduc.ascx" TagPrefix="uc1" TagName="FluidIntakeChartAdduc" %>




<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:FluidIntakeChartAdduc runat="server" ID="FluidIntakeChartAdduc" />
</asp:Content>

