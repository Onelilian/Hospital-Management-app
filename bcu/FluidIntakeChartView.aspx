<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="FluidIntakeChartView.aspx.cs" Inherits="bcu_FluidIntakeChartView" %>

<%@ Register Src="~/includeadm/FluidIntakeChartViewuc.ascx" TagPrefix="uc1" TagName="FluidIntakeChartViewuc" %>



<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:FluidIntakeChartViewuc runat="server" ID="FluidIntakeChartViewuc" />
</asp:Content>

