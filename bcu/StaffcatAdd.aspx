<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="StaffcatAdd.aspx.cs" Inherits="bcu_StaffcatAdd" %>

<%@ Register src="../includeadm/staffcategoryAdd.ascx" tagname="staffcategoryAdd" tagprefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    <uc1:staffcategoryAdd ID="staffcategoryAdd1" runat="server" />

</asp:Content>

