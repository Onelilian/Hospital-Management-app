<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="OperationInPutOutPutTreatment.aspx.cs" Inherits="bcu_OperationInPutOutPutTreatment" %>

<%@ Register Src="~/includeadm/OperationInPutOutPutTreatmentuc.ascx" TagPrefix="uc1" TagName="OperationInPutOutPutTreatmentuc" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:OperationInPutOutPutTreatmentuc runat="server" ID="OperationInPutOutPutTreatmentuc" />
</asp:Content>

