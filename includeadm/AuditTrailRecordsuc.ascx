<%@ Control Language="C#" AutoEventWireup="true" CodeFile="AuditTrailRecordsuc.ascx.cs" Inherits="Config_AuditTrailRecords" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<script src="/js/jquery-1.10.0.min.js" type="text/javascript"></script>
<script src="/js/jquery-ui.min.js" type="text/javascript"></script>
<link href="/css/jqueryui.css"
    rel="Stylesheet" type="text/css" />

<style type="text/css">
    #tblEmpDetails {
        width: 100%;
        border: 2px;
        border-color: black;
        padding: 4px;
        /*margin: 5px 5px 5px 5px;*/
        border-collapse: collapse;
    }

        #tblEmpDetails td {
            padding: 5px;
        }

    .normalRow {
        background-color: #FFFFFF;
    }

    .altRow {
        background-color: #EFEFEF;
    }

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
                <h4 class="page-title text-truncate text-dark font-weight-medium mb-1">Auditor's Trail Record</h4>
                <div class="d-flex align-items-center">
                    <nav aria-label="breadcrumb">
                        <ol class="breadcrumb m-0 p-0">
                            <li class="breadcrumb-item"><a href="index.html" class="text-muted">Home</a></li>
                            <li class="breadcrumb-item text-muted active" aria-current="page">Administration</li>
                        </ol>
                    </nav>
                </div>
            </div>
        </div>
    </div>

    <div class="container-fluid">
        <div class="col-sm-12" id="Panel1" runat="server">
            <div class="row">
                <div class="col-12">
                    <div class="card">
                        <div class="card-body">
                            <div class="panel-heading">
                                <h4 class="panel-title">Auditor&#39;s Trail</h4>
                            </div>
                            <p style="color: #FF0000; text-align: center">
                                <asp:Label ID="MessageLabel" runat="server" Style="color: #FF0000"></asp:Label>
                            </p>
                            <div class="row">
                                <div class="col-sm-4">
                                    <div class="form-group">
                                        <label>Select Date</label>
                                        <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Date is Required" ControlToValidate="dateTextBox" SetFocusOnError="true" EnableClientScript="true" ForeColor="Red"></asp:RequiredFieldValidator>--%>
                                        <asp:TextBox ID="dateTextBox" AutoCompleteType="Disabled" autocomplete="off" runat="server" class="form-control" TextMode="date"></asp:TextBox>
                                        <%-- <cc1:CalendarExtender ID="CalendarExtender2" CssClass="Calendar" runat="server" TargetControlID="dateTextBox"
                                            PopupButtonID="dateTextBox" Format="yyyy-MM-dd">
                                        </cc1:CalendarExtender>--%>

                                        <%-- <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ForeColor="Red" ControlToValidate="dateTextBox" ErrorMessage="Numbers only. Allowed special characters are / and - " ValidationExpression="[0-9-/]*$" SetFocusOnError="true" EnableClientScript="true"></asp:RegularExpressionValidator>--%>
                                    </div>
                                </div>
                                <div class="col-sm-2">
                                    <div class="form-group">
                                         <label>&nbsp; </label>
											<br />
                                        <asp:Button ID="SubmitButton" CausesValidation="true" runat="server" OnClick="SubmitButton_Click"
                                            Text="Filter By Date" class="btn btn-info" />
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>

                <div class="col-12">
                    <div class="card">
                        <div class="card-body">
                            <div class="panel-heading">
                                <h4 class="card-title"><b>Auditor's Trail List</b></h4>
                            </div>
                            <div class="row">
                                <div class="col-sm-12" id="Panel2" runat="server">
                                    <div class="panel panel-default">
                                        <div id="grid1" runat="server" class="grid-view table-responsive" style="height: auto; overflow: auto;" visible="true">
                                            <asp:HiddenField ID="hfSelectedRecord" runat="server" />
                                            <table id="tblEmpDetails" class="table table-striped table-bordered" style="width: 100%">
                                                <tr class="altRow bg-dark text-white">
                                                    <td><b>Table Name</b></td>
                                                    <td><b>Operation</b></td>
                                                    <td><b>Name</b></td>
                                                    <td><b>Date</b></td>
                                                    <td><b>Time</b></td>
                                                    <td><b>Field Name</b></td>
                                                    <td><b>New Value</b></td>
                                                    <td><b>Old Value</b></td>
                                                </tr>
                                                <asp:ListView ID="auditGridView" runat="server" OnPagePropertiesChanging="GridViewData_PagePropertiesChanging">
                                                    <ItemTemplate>
                                                        <tr class='<%# Convert.ToBoolean(Container.DataItemIndex % 2) ? "altRow" : "normalRow" %>'>
                                                            <td><%#Eval("tablename")%></td>
                                                            <td><%#Eval("operation") %></td>
                                                            <td><%#Eval("performedbyname") %></td>
                                                            <td style="white-space:nowrap"><%#Eval("occurreddate") %></td>
                                                            <td style="white-space:nowrap"><%#Eval("timeoccurred") %></td>
                                                            <td><%#Eval("fieldname") %></td>
                                                            <td><%#Eval("newvalue") %></td>
                                                            <td><%#Eval("oldvalue") %></td>
                                                        </tr>
                                                    </ItemTemplate>
                                                    <EmptyDataTemplate>
                                                        No data
                                                    </EmptyDataTemplate>
                                                </asp:ListView>
                                                <tr class="altRow">
                                                    <td colspan="8">Go to page: &nbsp; &nbsp;
                    <asp:DataPager ID="DataPager1" runat="server" PagedControlID="auditGridView" PageSize="100">
                        <Fields>
                            <asp:NumericPagerField ButtonType="Button" CurrentPageLabelCssClass="btn btn-primary" NumericButtonCssClass="btn btn-dark" NextPreviousButtonCssClass="btn btn-dark" />
                        </Fields>
                    </asp:DataPager>
                                                    </td>
                                                </tr>
                                            </table>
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
<script type="text/javascript">
    $(document).ready(function () {
        $('#tblEmpDetails').DataTable();
    });
</script>

<script type="text/javascript">
    var list = document.getElementsByTagName("li")
    for (var i = 0; i < list.length; i++) {
        if (list[i].classList.contains('active')) {
            list[i].classList.remove("active");
        }
    } document.getElementById("app4").classList.add("active");
</script>
