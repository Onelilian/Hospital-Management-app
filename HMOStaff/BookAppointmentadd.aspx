<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="BookAppointmentadd.aspx.cs" Inherits="bcu_BookAppointmentadd" %>

<%@ Register src="~/HMOStaff/BookAppointmentadd.ascx" TagPrefix="uc1" TagName="BookAppointmentadd" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:BookAppointmentadd runat="server" ID="BookAppointmentadd" />
</asp:Content>

