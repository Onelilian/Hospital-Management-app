<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="StaffAttendanceAnalysis.aspx.cs" Inherits="Aadm_StaffAttendanceAnalysis" %>

<%@ Register src="StaffAttendanceAnalysis.ascx" tagname="StaffAttendanceAnalysis" tagprefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:StaffAttendanceAnalysis ID="StaffAttendanceAnalysis1" runat="server" />
</asp:Content>

