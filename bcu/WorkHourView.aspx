<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="WorkHourView.aspx.cs" Inherits="bcu_WorkHourView" %>

<%@ Register Src="~/includeadm/WorkHourView.ascx" TagPrefix="uc1" TagName="WorkHourView" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:WorkHourView runat="server" ID="WorkHourView" />
</asp:Content>

