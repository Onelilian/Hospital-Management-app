<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="ChildHealthCareAddl.aspx.cs" Inherits="InPatientV_ChildHealthCareAddl" %>

<%@ Register Src="~/InPatient/ChildHealthCareAdduc.ascx" TagPrefix="uc1" TagName="ChildHealthCareAdduc" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:ChildHealthCareAdduc runat="server" id="ChildHealthCareAdduc" />
</asp:Content>

