<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="VaccineAdd.aspx.cs" Inherits="bcu_VaccineAdd" %>

<%@ Register Src="~/includeadm/Vaccineadduc.ascx" TagPrefix="uc1" TagName="Vaccineadduc" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <uc1:Vaccineadduc runat="server" ID="Vaccineadduc" />
</asp:Content>

