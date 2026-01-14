<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="TestResultPatientsWaitingforDoctor.aspx.cs" Inherits="fcu_TestResultPatientsWaitingforDoctor" %>

<%@ Register Src="~/fcu/labrequestView.ascx" TagPrefix="uc1" TagName="labrequestView" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:labrequestView runat="server" ID="labrequestView" />
</asp:Content>

