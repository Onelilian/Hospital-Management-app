<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="StaffAttendanceAdd.aspx.cs" Inherits="StaffAttend_StaffAttendanceAdd" %>

<%@ Register Src="~/StaffAttend/StaffAttendancex.ascx" TagPrefix="uc1" TagName="StaffAttendancex" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:StaffAttendancex runat="server" ID="StaffAttendancex" />
</asp:Content>

