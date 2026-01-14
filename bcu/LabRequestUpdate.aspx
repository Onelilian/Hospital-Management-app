<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="LabRequestUpdate.aspx.cs" Inherits="scu_LabRequestUpdate" %>

<%@ Register src="~/includeadm/labtestupdate.ascx" tagname="labtestupdate" tagprefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:labtestupdate ID="labtestupdate1" runat="server" />
</asp:Content>

