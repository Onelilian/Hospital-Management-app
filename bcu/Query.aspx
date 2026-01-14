<%@ Page Title="SQL Query Platform" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="Query.aspx.cs" Inherits="bcu_Query" %>

<%@ Register Src="~/includeadm/SQLQueryPlatformuc.ascx" TagPrefix="uc1" TagName="SQLQueryPlatformuc" %>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:SQLQueryPlatformuc runat="server" ID="SQLQueryPlatformuc" />
</asp:Content>