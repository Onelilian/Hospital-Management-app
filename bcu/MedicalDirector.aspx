<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="MedicalDirector.aspx.cs" Inherits="MedicalDirector" MaintainScrollPositionOnPostback="true" %>

<%@ Register Src="~/includeadm/DoctorPageNew.ascx" TagPrefix="uc1" TagName="DoctorPageNew" %>



<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:DoctorPageNew runat="server" ID="DoctorPageNew" />
</asp:Content>

