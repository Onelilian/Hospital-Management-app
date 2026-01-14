<%@ Control Language="C#" AutoEventWireup="true" CodeFile="PatientBillStatementDetailsAdd.ascx.cs" Inherits="includeadm_PatientBillStatementDetailsAdd" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<style type="text/css">
    .Calendar .ajax__calendar_container {
        background-color: #DEF1F4;
        border: solid 1px #77D5F7;
        width: 250px;
    }

    .Calendar .ajax__calendar_body {
        width: 200px;
        height: 180px; /* modified */
        position: relative;
        background-color: #DEF1F4;
        border: solid 1px #77D5F7;
    }

    .Calendar .ajax__calendar_day {
        font-family: Tahoma, Calibri, sans-serif;
        font-size: 11px;
        text-align: center;
        font-weight: bold;
        text-shadow: 0px 0px 2px #D3D3D3;
        text-align: center !important;
        border: solid 1px #E0E0E0;
        text-transform: uppercase;
        margin: 1px;
        width: 25px !important;
        color: #004080;
        padding-top: 3px;
        background-color: white;
        height: 25px; /* added */
    }

    .Calendar .ajax__calendar_year {
        border: solid 1px #E0E0E0;
        font-family: Tahoma, Calibri, sans-serif;
        font-size: 10px;
        text-align: center;
        font-weight: bold;
        text-shadow: 0px 0px 2px #D3D3D3;
        text-align: center !important;
        vertical-align: middle;
        margin: 1px;
        color: #004080;
        padding-top: 3px;
        background-color: white;
        height: 40px; /* added */
    }

    .Calendar .ajax__calendar_month {
        border: solid 1px #E0E0E0;
        font-family: Tahoma, Calibri, sans-serif;
        font-size: 10px;
        text-align: center;
        font-weight: bold;
        text-shadow: 0px 0px 2px #D3D3D3;
        text-align: center !important;
        vertical-align: middle;
        margin: 1px;
        color: #004080;
        padding-top: 3px;
        background-color: white;
        height: 40px; /* added */
    }
</style>
<div class="page-wrapper">
    <div class="page-breadcrumb">
        <div class="row">
            <div class="col-7 align-self-center">
                <h4 class="page-title text-truncate text-dark font-weight-medium mb-1">Register New Staff</h4>
                <div class="d-flex align-items-center">
                    <nav aria-label="breadcrumb">
                        <ol class="breadcrumb m-0 p-0">
                            <li class="breadcrumb-item"><a href="index.html" class="text-muted">Home</a></li>
                            <li class="breadcrumb-item text-muted active" aria-current="page">Staff Management</li>
                        </ol>
                    </nav>
                </div>
            </div>
        </div>
    </div>

    <div class="container-fluid">
        <div class="row">
            <div class="col-12">
                <div class="card">
                    <div class="card-body">
                        <%-- <h4 class="card-title">Add Staff Record</h4>--%>
                        <div class="form-body">
                            <div class="row">
                                <div class="col-sm-12">
                                    <div class="panel panel-default">
                                        <div class="panel-heading">
                                            <h4 class="panel-title">Add Patient Bill Statement Details</h4>
                                        </div>
                                        <p style="color: #FF0000; text-align: center">
                                            <asp:Label ID="MessageLabel" runat="server" Style="color: #FF0000"></asp:Label>
                                        </p>
                                        <div class="row">
                                            <div class="col-sm-6">
                                                <div class="form-group">
                                                    <label>Patient</label>
                                                    <asp:DropDownList ID="ddlName" runat="server" class="form-control"></asp:DropDownList>
                                                </div>
                                            </div>
                                            <div class="col-sm-6">
                                                <div class="form-group">
                                                    <label>Visting Description</label>
                                                    <asp:DropDownList ID="ddlVi" runat="server" class="form-control"></asp:DropDownList>
                                                </div>
                                            </div>
                                            <div class="col-sm-6">
                                                <div class="form-group">
                                                    <label>Service Charge</label>
                                                    <asp:DropDownList ID="ddlsc" runat="server" class="form-control"></asp:DropDownList>
                                                </div>
                                            </div>
                                            <div class="col-sm-6">
                                                <div class="form-group">
                                                    <label>Amount</label>
                                                    <asp:TextBox ID="txtAm" runat="server" class="form-control"></asp:TextBox>
                                                   <%-- <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Required" ControlToValidate="txtAm" SetFocusOnError="true" EnableClientScript="true" ForeColor="Red"></asp:RequiredFieldValidator>--%>
                                                   <%-- <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ForeColor="Red" ControlToValidate="txtAm" ErrorMessage="Enter numeric characters only" ValidationExpression="[0-9.]*$" SetFocusOnError="true" EnableClientScript="true"></asp:RegularExpressionValidator>--%>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-sm-6">
                                                <div class="form-group">
                                                    <label>Bill Date</label>
                                                    <asp:TextBox ID="txtDate" runat="server" class="form-control" TextMode="Date"></asp:TextBox>
                                                   <%-- <ajaxToolkit:CalendarExtender ID="CalendarExtender4" runat="server"
                                                        Format="yyyy-MM-dd" PopupButtonID="txtDate" CssClass="Calendar"
                                                        TargetControlID="txtDate">
                                                    </ajaxToolkit:CalendarExtender>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Required" ControlToValidate="txtDate" SetFocusOnError="true" EnableClientScript="true" ForeColor="Red"></asp:RequiredFieldValidator>--%>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-sm-6">
                                                <div class="clearfix"></div>
                                                <asp:Button ID="SubmitButton" runat="server" OnClick="SubmitButton_Click" class="btn btn-info" Text="Submit" />
                                                &nbsp;<asp:Button ID="CancelButton" runat="server"
                                                    OnClientClick="return confirm('Are you sure you want to cancel this record?');" Class="btn btn-dark" Text="Cancel" OnClick="CancelButton_Click" />
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</div>
<script src="/assets/libs/jquery/dist/jquery.min.js"></script>
