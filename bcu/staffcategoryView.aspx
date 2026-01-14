<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="staffcategoryView.aspx.cs" Inherits="bcu_staffcategoryView" %>

<%@ Register Src="~/includeadm/staffcategoryView.ascx" TagPrefix="uc1" TagName="staffcategoryView" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:staffcategoryView runat="server" ID="staffcategoryView" />
</asp:Content>

