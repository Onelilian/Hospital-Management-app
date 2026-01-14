<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="BookAppointmentadd.aspx.cs" Inherits="bcu_BookAppointmentadd" %>

<%@ Register Src="~/includeadm/BookAppointmentadduc.ascx" TagPrefix="uc1" TagName="BookAppointmentadduc" %>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:BookAppointmentadduc runat="server" ID="BookAppointmentadduc" />
</asp:Content>

