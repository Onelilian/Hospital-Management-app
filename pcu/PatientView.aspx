<%@ Page Title="" Language="C#" MasterPageFile="~/Pat.master" AutoEventWireup="true" CodeFile="PatientView.aspx.cs" Inherits="pcu_PatientView" %>

<%@ Register Src="~/pcu/patientView.ascx" TagPrefix="uc1" TagName="patientView" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:patientView runat="server" ID="patientView" />
</asp:Content>

