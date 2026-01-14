<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="PatientView.aspx.cs" Inherits="bcu_PatientView" %>

<%@ Register Src="~/includeadm/PatientNewPageView.ascx" TagPrefix="uc1" TagName="PatientNewPageView" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
  
    <uc1:PatientNewPageView runat="server" ID="PatientNewPageView" />
</asp:Content>

