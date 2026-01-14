<%@ Control Language="C#" AutoEventWireup="true" CodeFile="Attendancemark.ascx.cs" Inherits="CO_include_include_WebUserControl" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>




<style type="text/css">
    .table {
        width: 488px;
    }
</style>

<style type="text/css">
    .Calendar .ajax__calendar_container {
        background-color: #359FDC;
        border: solid 1px #77D5F7;
        width: 250px;
    }

    .Calendar .ajax__calendar_body {
        width: 200px;
        height: 180px; /* modified */
        position: relative;
        background-color: #359FDC;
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

    .auto-style1 {
        color: #800000;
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

            <div class="container-fluid">
                <div class="row">
                    <div class="col-12">
                        <div class="card">
                            <div class="card-body">
                                <div class="row">
                                    <div class="col-xs-12">
                                        <div class="box box-primary">
                                            <div class="box-header">
                                                <h3 class="box-title">STAFF ATTENDANCE SIGNIN TRACKING</h3>
                                            </div>
                                            <div class="form-body">
                                                <div class="box-body">
                                                    <!-- general form elements -->
                                                    <div class="box box-primary">
                                                        <!-- form start -->
                                                        <p style="color: #FF0000; text-align: center">
                                                            <asp:Label ID="MessageLabel" runat="server" Style="color: #FF0000"></asp:Label>
                                                        </p>
                                                        <div class="box-body">
                                                            <div class="row">
                                                                <div class="col-sm-6">
                                                                    <div class="form-group">
                                                                        <label for="exam">Staff:</label>
                                                                        <asp:DropDownList ID="ddEmployeeNo" runat="server" CssClass="form-control">
                                                                        </asp:DropDownList>
                                                                    </div>
                                                                </div>
                                                                <div class="col-sm-6">
                                                                    <div class="form-group">
                                                                        <label>Attendance Time:</label>
                                                                        <asp:TextBox ID="txtAttendDat" TextMode="Date" runat="server" class="form-control"></asp:TextBox>
                                                                    </div>
                                                                </div>
                                                                <div class="col-sm-6">
                                                                    <div class="form-group">
                                                                        <label>Attendance Day:</label>
                                                                        <asp:TextBox ID="txtAttenDay" runat="server" class="form-control"></asp:TextBox>
                                                                    </div>
                                                                </div>
                                                                <div class="col-sm-6">
                                                                    <div class="form-group">
                                                                        <label>Time in:</label>
                                                                        <asp:TextBox ID="txtTimeIn" TextMode="Time" runat="server" class="form-control"></asp:TextBox>
                                                                        <br />
                                                                        <br />
                                                                    </div>
                                                                </div>
                                                                <div class="col-sm-6">
                                                                    <div class="form-group">
                                                                        <label class="auto-style1">Sign Your Attendance:&nbsp;&nbsp;</label><asp:RadioButtonList ID="ddlattendance" runat="server" class="form-control" RepeatDirection="Horizontal" Style="color: #800000">
                                                                            <asp:ListItem Value="1">Present</asp:ListItem>
                                                                            <asp:ListItem Value="0">Absent</asp:ListItem>
                                                                        </asp:RadioButtonList>
                                                                    </div>
                                                                </div>
                                                                <div class="col-sm-6">
                                                                    <div class="form-group">
                                                                        Comment:&nbsp;
                                    <asp:TextBox ID="txtDailyComment" runat="server" class="form-control"></asp:TextBox>
                                                                        <br />

                                                                    </div>
                                                                </div>
                                                            </div>
                                                            <div class="row">
                                                                <div class="col-sm-6">
                                                                    <div class="form-group">

                                                                        <div class="box-footer">
                                                                            <asp:Button ID="submitButton" runat="server" class="btn btn-primary" Text="Submit" OnClick="SubmitButton_Click" />
                                                                            &nbsp;&nbsp;
                                                                    <asp:Button ID="deleteButton" Visible="false" runat="server" class="btn btn-info" Text="Delete" OnClick="DeleteButton_Click" OnClientClick="return confirm('Are you sure you really want to delete this record?');" />

                                                                            <asp:Button ID="cancelButton" runat="server" class="btn btn-info" Text="Cancel" OnClick="CancelButton_Click"
                                                                                OnClientClick="return confirm('Are you sure you want to cancel this record?');" />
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
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</div>
<script src="/assets/libs/jquery/dist/jquery.min.js"></script>
<script src="/js/jquery-1.10.0.min.js" type="text/javascript"></script>
<script src="/js/jquery-ui.min.js" type="text/javascript"></script>
<link href="/css/jqueryui.css" rel="stylesheet" type="text/css" />

<script type="text/javascript">

    var list = document.getElementsByTagName("li")
    for (var i = 0; i < list.length; i++) {
        if (list[i].classList.contains('active')) {
            list[i].classList.remove("active");
        }
    }
    document.getElementById("app3").classList.add("active");
</script>
