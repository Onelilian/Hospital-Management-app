<%@ Control Language="C#" AutoEventWireup="true" CodeFile="NurseTreatmentSheetViewuc.ascx.cs" Inherits="includeadm_NurseTreatmentSheetViewuc" %>

<script src="/js/jquery-1.10.0.min.js" type="text/javascript"></script>
<script src="/js/jquery-ui.min.js" type="text/javascript"></script>
<link href="/css/jqueryui.css" rel="Stylesheet" type="text/css" />

<style type="text/css">
    .sub-heading {
        position: relative;
        background-color: #E5F8F6;
        padding: 8px 5px;
    }

        .sub-heading h2 {
            font-size: 14px;
            font-weight: 600;
        }

    .panel-close {
        position: absolute;
        top: 5px;
        right: 20px;
    }

    .auto-style1 {
        color: #FF0000;
    }
</style>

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
                $("[id$=hfPatientId]").val(i.item.val);
            },
            minLength: 3
        });
    });
</script>
<div class="page-wrapper">
    <div class="page-breadcrumb">
        <div class="row">
            <div class="col-7 align-self-center">
                <h4 class="page-title text-truncate text-dark font-weight-medium mb-1">NURSE TREATMENT SHEET (DRUG CHART)</h4>
                <div class="d-flex align-items-center">
                    <nav aria-label="breadcrumb">
                        <ol class="breadcrumb m-0 p-0">
                            <li class="breadcrumb-item"><a href="index.html" class="text-muted">Home</a></li>
                            <li class="breadcrumb-item text-muted active" aria-current="page">Nurse Treatment</li>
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
                        <div class="panel-heading">
                            <h4 class="card-title"><b>NURSE TREATMENT SHEET (DRUG CHART)</b></h4>
                        </div>
                        <div class="row">
                            <div class="col-sm-6">
                                <div class="form-group">
                                    <label>Treatment Date</label>
                                    <asp:TextBox ID="txtTreatmentDate" runat="server" class="form-control" TextMode="Date" AutoPostBack="true" OnTextChanged="txtTreatmentDate_TextChanged"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-sm-6">
                                <div class="form-group">
                                    <label>Patient Name or File Number</label>
                                    <asp:TextBox ID="txtSearch" runat="server" AutoPostBack="true" OnTextChanged="txtSearch_TextChanged" class="form-control"></asp:TextBox>
                                    <asp:HiddenField runat="server" ID="hfPatientId" />
                                </div>
                            </div>
                            <div style="text-align: center">
                                <asp:Label runat="server" ID="MessageLabel" ForeColor="Red"></asp:Label>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <div runat="server" id="hideGrid" visible="false">
            <div class="row">
                <div class="col-12">
                    <div class="card">
                        <div style="text-align: center">
                            <asp:Label ID="Label1" ForeColor="Red" runat="server"></asp:Label>
                        </div>
                        <div class="card-body">

                            <div class="table-responsive">
                                <table id="tblListOfStudents" class="table table-bordered" style="width: 100%">
                                    <tr class="bg-dark text-white">
                                        <td>
                                            <b>Patient Name</b>
                                        </td>
                                        <td>
                                            <b>Time</b>
                                        </td>
                                        <td style="white-space: nowrap">
                                            <b>Treatment Type</b>
                                        </td>
                                        <td style="white-space: nowrap">
                                            <b>Treatment Given</b>
                                        </td>
                                        <td style="white-space: nowrap">
                                            <b>Dose</b>
                                        </td>
                                        <td style="white-space: nowrap">
                                            <b>Route</b>
                                        </td>
                                    </tr>

                                    <asp:ListView ID="grdSiblingRecords" runat="server">
                                        <ItemTemplate>
                                            <tr>
                                                <td>
                                                    <asp:HiddenField runat="server" ID="TreatmentSheetId" Value='<%# Eval("TreatmentSheetId")%>' />
                                                    <%# Eval("PatientName")%>
                                                </td>
                                                <td>
                                                    <%# Eval("TreatmentTime")%>
                                                </td>
                                                <td>
                                                    <%# Eval("TreatmentType")%>
                                                </td>
                                                <td>
                                                    <%# Eval("TreatmentName")%>
                                                </td>
                                                <td>
                                                    <%# Eval("Dosage")%>
                                                </td>
                                                <td>
                                                    <%# Eval("TreatmentRoute")%>
                                                </td>
                                            </tr>
                                        </ItemTemplate>
                                    </asp:ListView>
                                </table>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</div>


<script type="text/javascript">

    var list = document.getElementsByTagName("li")
    for (var i = 0; i < list.length; i++) {
        if (list[i].classList.contains('active')) {
            list[i].classList.remove("active");
        }
    }
    document.getElementById("app18").classList.add("active");
</script>
