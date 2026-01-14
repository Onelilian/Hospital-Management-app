<%@ Control Language="C#" AutoEventWireup="true" CodeFile="OperationPatientVitaluc.ascx.cs" Inherits="includeadm_OperationPatientVitaluc" %>

<script src="/js/jquery-1.10.0.min.js" type="text/javascript"></script>
<script src="/js/jquery-ui.min.js" type="text/javascript"></script>
<link href="/css/jqueryui.css" rel="Stylesheet" type="text/css" />


<script type="text/javascript">
    $(function () {
        $("[id$=txtSearch]").autocomplete({
            source: function (request, response) {
                $.ajax({
                    url: '<%=ResolveUrl("~/About.aspx/GetPatient") %>',
                    data: "{ 'prefix': '" + request.term + "'}",
                    dataType: "json",
                    type: "POST",
                    contentType: "application/json; charset=utf-8",
                    success: function (data) {
                        response($.map(data.d, function (item) {
                            return {
                                label: item.split('-')[0],
                                val: item.split('-')[1]
                            }
                        }))
                    },
                    error: function (response) {
                        alert(response.responseText);
                    },
                    failure: function (response) {
                        alert(response.responseText);
                    }
                });
            },
            select: function (e, i) {
                $("[id$=hfStaffId]").val(i.item.val);
            },
            minLength: 3
        });
    });
</script>

<div class="page-wrapper">
    <div class="page-breadcrumb">
        <div class="row">
            <div class="col-7 align-self-center">
                <h4 class="page-title text-truncate text-dark font-weight-medium mb-1">Operation Vitals</h4>
                <div class="d-flex align-items-center">
                    <nav aria-label="breadcrumb">
                        <ol class="breadcrumb m-0 p-0">
                            <li class="breadcrumb-item"><a href="index.html" class="text-muted">Home</a></li>
                            <li class="breadcrumb-item text-muted active" aria-current="page">Medical Services</li>
                        </ol>
                    </nav>
                </div>
            </div>
        </div>
    </div>


    <div class="container-fluid">
        <div class="row">
            <div class="col-sm-12" runat="server" id="patientPage" visible="true">
                    <div class="card">
                        <div class="card-body">
                            <div class="panel-heading">
                                <h4 class="panel-title">Add Patient Vital Signs</h4>
                            </div>
                            <p style="color: #FF0000; text-align: center">
                                <asp:Label ID="MessageLabel" runat="server" Style="color: #FF0000"></asp:Label>
                            </p>

                            <div class="panel-body">
                                <div class="col-sm-12">
                                    <div class="panel-body">
                                        <div class="row">
                                            <div class="col-sm-6" style="margin-right: 0 !important;">
                                                <div class="form-group">
                                                    <label>Search Patient by Name or UHID</label>
                                                    <asp:TextBox ID="txtSearch" class="form-control" runat="server" Width="100%"></asp:TextBox>

                                                    <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server"
                                                        ValidationExpression="[a-zA-Z0-9 ]*$" SetFocusOnError="true" EnableClientScript="true" ErrorMessage="Only alphabets or numbers required" ForeColor="Red" ControlToValidate="txtSearch" Display="Dynamic"></asp:RegularExpressionValidator>
                                                    <asp:HiddenField ID="hfStaffId" runat="server" />
                                                </div>
                                            </div>
                                            <div class="col-sm-2" style="margin-left: 0 !important;">
                                                <div class="form-group">
                                                    <label>&nbsp; </label>
                                                    <br />
                                                    <asp:Button ID="Button1" runat="server" CausesValidation="false" OnClick="Submit" class="btn btn-info" Text="Search" />
                                                </div>
                                            </div>
                                        </div>

                                        <div class="row" runat="server" id="hidefollowupVitals" visible="false">
                                            <div class="panel-heading col-sm-12">
                                                <h4 class="panel-title">OPERATION -  PATIENT'S VITALS</h4>
                                            </div>
                                            <div class="col-sm-12">
                                                <table id="tblListOfPatientVitals" class="table table-striped table-bordered" style="width: 100%">
                                                    <tr class="bg-dark text-white">
                                                        <td>
                                                            <b>Date</b>
                                                        </td>
                                                        <td style="white-space: nowrap">
                                                            <b>Temperature(°C)</b>
                                                        </td>
                                                        <td style="white-space: nowrap">
                                                            <b>Blood Pressure(mm Hg)</b>
                                                        </td>
                                                        <td style="white-space: nowrap">
                                                            <b>Pulse Rate(b/m)</b>
                                                        </td>
                                                        <td style="white-space: nowrap">
                                                            <b>Respiratory Rate(c/m)</b>
                                                        </td>
                                                        <td style="white-space: nowrap">
                                                            <b>Visit Time</b>
                                                        </td>
                                                    </tr>

                                                    <asp:ListView ID="grdPatientRecords" OnItemDataBound="grdPatientRecords_ItemDataBound" OnItemCreated="grdPatientRecords_ItemCreated" runat="server">
                                                        <ItemTemplate>
                                                            <tr>
                                                                <td>
                                                                    <asp:TextBox ID="txtVisitDate" TextMode="Date" runat="server" class="form-control">
                                                                    </asp:TextBox>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox ID="txtPatientTem1" placeholder="Patient's Temperature" runat="server" AutoComplete="off" class="form-control" />
                                                                    <asp:HiddenField ID="OperationPatientVitalId" runat="server" />

                                                                </td>
                                                                <td>
                                                                    <asp:TextBox ID="txtPatientBp1" placeholder="Blood Pressure" runat="server" AutoComplete="off" class="form-control" />
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox runat="server" ID="txtPulseRate1" AutoComplete="off" class="form-control">  </asp:TextBox>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox ID="txtRespRate1" runat="server" AutoComplete="off" class="form-control" />
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox ID="txtVisitTime1" runat="server" AutoComplete="off" class="form-control" TextMode="Time" />
                                                                </td>
                                                            </tr>
                                                        </ItemTemplate>
                                                    </asp:ListView>
                                                    <tr>
                                                        <td colspan="6" style="text-align: right;">
                                                            <button id="ButtonAdd" class="btn btn-info fa fa-plus" onserverclick="ButtonAdd_Click" causesvalidation="false" runat="server">&nbsp;Add more vitals&nbsp;</button>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-sm-6">
                                                <div class="clearfix"></div>
                                                <asp:Button ID="SubmitButton" runat="server" CausesValidation="true" Text="Submit" class="btn btn-info" OnClick="SubmitButton_Click" />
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
