<%@ Control Language="C#" AutoEventWireup="true" CodeFile="DoctorPage.ascx.cs" Inherits="includeadm_DoctorPage" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>


<%--<script src="/plugins/jQuery/jQuery-2.1.4.min.js"></script>--%>
<%--<script src="/Scripts/jQuery-2.1.4.min.js"></script>
<script src="/webfonts/bootstrap.js"></script>
<link href="/Scripts/bootstrap.css" rel="stylesheet" type="text/css" />--%>

<script src="/js/jquery-1.10.0.min.js" type="text/javascript"></script>
<script src="/js/jquery-ui.min.js" type="text/javascript"></script>
<link href="/css/jqueryui.css" rel="Stylesheet" type="text/css" />

<script src="/js/bootstrap.3.0.3.min.js"></script>
<link href="/Content/bootstrap3.0.3.min.css" rel="stylesheet" media="screen" />


<script type="text/javascript">
    $(function () {
        $("[id$=ContentPlaceHolder1_DoctorPage1_gvPrescription_txtSearchDrug_0]").autocomplete({
            source: function (request, response) {
                $.ajax({
                    url: '<%=ResolveUrl("~/About.aspx/GetDrug") %>',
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
                $("[id$=ContentPlaceHolder1_DoctorPage1_gvPrescription_txtDrugid_0]").val(i.item.val);
            },
            minLength: 3
        });
    });
</script>


<script type="text/javascript">
    $(function () {
        $("[id$=ContentPlaceHolder1_DoctorPage1_gvPrescription_txtSearchDrug_1]").autocomplete({
            source: function (request, response) {
                $.ajax({
                    url: '<%=ResolveUrl("~/About.aspx/GetDrug") %>',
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
                $("[id$=ContentPlaceHolder1_DoctorPage1_gvPrescription_txtDrugid_1]").val(i.item.val);
            },
            minLength: 3
        });
    });
</script>

<script type="text/javascript">
    $(function () {
        $("[id$=ContentPlaceHolder1_DoctorPage1_gvPrescription_txtSearchDrug_2]").autocomplete({
            source: function (request, response) {
                $.ajax({
                    url: '<%=ResolveUrl("~/About.aspx/GetDrug") %>',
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
                $("[id$=ContentPlaceHolder1_DoctorPage1_gvPrescription_txtDrugid_2]").val(i.item.val);
            },
            minLength: 3
        });
    });
</script>

<script type="text/javascript">
    $(function () {
        $("[id$=ContentPlaceHolder1_DoctorPage1_gvPrescription_txtSearchDrug_3]").autocomplete({
            source: function (request, response) {
                $.ajax({
                    url: '<%=ResolveUrl("~/About.aspx/GetDrug") %>',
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
                $("[id$=ContentPlaceHolder1_DoctorPage1_gvPrescription_txtDrugid_3]").val(i.item.val);
            },
            minLength: 3
        });
    });
</script>


<script type="text/javascript">
    $(function () {
        $("[id$=ContentPlaceHolder1_DoctorPage1_gvPrescription_txtSearchDrug_4]").autocomplete({
            source: function (request, response) {
                $.ajax({
                    url: '<%=ResolveUrl("~/About.aspx/GetDrug") %>',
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
                $("[id$=ContentPlaceHolder1_DoctorPage1_gvPrescription_txtDrugid_4]").val(i.item.val);
            },
            minLength: 3
        });
    });
</script>

<script type="text/javascript">
    $(function () {
        $("[id$=ContentPlaceHolder1_DoctorPage1_gvPrescription_txtSearchDrug_5]").autocomplete({
            source: function (request, response) {
                $.ajax({
                    url: '<%=ResolveUrl("~/About.aspx/GetDrug") %>',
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
                $("[id$=ContentPlaceHolder1_DoctorPage1_gvPrescription_txtDrugid_5]").val(i.item.val);
            },
            minLength: 3
        });
    });
</script>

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

<style type="text/css">
    #tblEmpDetails {
        width: 100%;
        padding: 4px;
        /*margin: 5px 5px 5px 5px;*/
        border-collapse: collapse;
    }

        #tblEmpDetails td {
            padding: 5px;
        }

    #tblEmpDetailsPrescription {
        width: 100%;
        padding: 4px;
        /*margin: 5px 5px 5px 5px;*/
        border-collapse: collapse;
    }

        #tblEmpDetailsPrescription td {
            padding: 5px;
        }

    #tblEmpDetailsLabTest {
        width: 100%;
        border: 2px;
        padding: 4px;
        /*margin: 5px 5px 5px 5px;*/
        border-collapse: collapse;
    }

    #tblEmpDetailsLabTest td {
        padding: 5px;
    }


    .normalRow {
        background-color: #FFFFFF;
    }

    .altRow {
        background-color: #EFEFEF;
    }

    h4.title {
        font-size: 18px;
        font-weight: 600;
    }

    .title {
        margin-bottom: 0;
        text-transform: uppercase;
        background-color: inherit;
        display: inline;
        padding: 0;
    }

    .modal-sm {
        width: 98% !important;
        height: auto !important;
        right: 0 !important;
        position: absolute;
        float: left;
        left: 2%;
        top: 5%;
    }
</style>

<style type="text/css" media="print">
    body {
        zoom: 90% !important;
    }
</style>



<script type="text/javascript">
    function openModal() {
        $('#popup').modal('show');
    }

</script>

<script type="text/javascript">
    function openModalx() {
        $('#popupx').modal('show');
    }

</script>

<p style="color: #FF0000; text-align: center">
    <asp:Label ID="Label1" runat="server"></asp:Label>
</p>


<div class="page-wrapper">
    <div class="page-breadcrumb">
        <div class="row">
            <div class="col-7 align-self-center">
                <h4 class="page-title text-truncate text-dark font-weight-medium mb-1">Add Item</h4>
                <div class="d-flex align-items-center">
                    <nav aria-label="breadcrumb">
                        <ol class="breadcrumb m-0 p-0">
                            <li class="breadcrumb-item"><a href="index.html" class="text-muted">Home</a></li>
                            <li class="breadcrumb-item text-muted active" aria-current="page">Patient Records</li>
                        </ol>
                    </nav>
                </div>
            </div>
        </div>
    </div>
    <div class="container-fluid">
        <div class="row">
            <div runat="server" id="WaitingListId" visible="true">
                <div class="row">
                    <div class="col-12">
                        <div class="card">
                            <div class="card-body">
                                <div class="panel-heading">
                                    <h4 class="panel-title"><b>WAITING PATIENT(S)</b></h4>
                                </div>
                                <div class="panel-body">
                                    <div id="grid3WaitingPat" runat="server" class="grid-view table-responsive">
                                        <asp:HiddenField ID="HiddenField4" runat="server" />
                                        <table id="tblEmpDetailsx" class="table table-striped table-bordered" style="width: 100%;">
                                            <tr class="altRow bg-dark text-white ">
                                                <td><b>No.</b> </td>
                                                <td><b>Name</b> </td>
                                                <td><b>Room No.</b> </td>
                                                <td><b>UHID No.</b> </td>
                                                <td><b>Patient ID</b> </td>
                                                <td><b>Ward</b> </td>
                                                <td><b>Patient Category</b> </td>
                                                <td><b>Doctor's Name</b> </td>
                                                <td><b>Visit Date</b> </td>
                                                <td><b>Visit Time</b> </td>
                                                <%--<td><b>Status</b> </td>--%>
                                                <td><b>Age</b> </td>
                                                <td><b>Patient Type</b> </td>
                                                <td style="width: 200px;"><b>Action</b></td>
                                            </tr>
                                            <asp:ListView ID="GridWaitingPat" runat="server" OnItemCommand="GridWaitingPat_ItemCommand" OnPagePropertiesChanging="GridWaitingPat_PagePropertiesChanging">
                                                <ItemTemplate>
                                                    <tr class='<%# Convert.ToBoolean(Container.DataItemIndex % 2) ? "altRow" : "normalRow" %>'>
                                                        <td>
                                                            <%#Container.DataItemIndex+1%>
                                                        </td>
                                                        <td>
                                                            <%#Eval("Name")%>
                                                        </td>
                                                        <td>
                                                            <%#Eval("RoomNo")%>
                                                        </td>
                                                        <td>
                                                            <%#Eval("UHIDNo")%>
                                                        </td>
                                                        <td>
                                                            <%#Eval("PatientId")%>
                                                        </td>
                                                        <td>
                                                            <%#Eval("Ward")%>
                                                        </td>
                                                        <td>
                                                            <%#Eval("PatientCat")%>
                                                        </td>
                                                        <td>
                                                            <%#Eval("DoctorName")%> 
                                                        </td>
                                                        <td>
                                                            <%#Eval("WaitingDate")%>
                                                        </td>
                                                        <td runat="server" style="color: blue">
                                                            <%#Eval("WaitingTime")%>
                                                        </td>
                                                        <%--<td>
                                            <%#Eval("Status")%>
                                        </td>--%>
                                                        <td>
                                                            <%#Eval("Age")%>
                                                        </td>
                                                        <td>
                                                            <%#Eval("PatientType")%>
                                                        </td>
                                                        <td style="width: 200px;">
                                                            <asp:LinkButton ID="LinkButton1" runat="server" ForeColor="Blue" Font-Bold="true"
                                                                CommandArgument='<%# Bind("PatientInWaitID")%>' Text="See Patient" CommandName="Edt"></asp:LinkButton><br />
                                                            <asp:LinkButton ID="LinkButton3" runat="server" ForeColor="Red" Font-Bold="true"
                                                                CommandArgument='<%# Bind("PatientInWaitID")%>' Text="View History" CommandName="View"></asp:LinkButton>
                                                        </td>
                                                    </tr>
                                                </ItemTemplate>
                                                <EmptyDataTemplate>
                                                    No data
                                                </EmptyDataTemplate>
                                            </asp:ListView>
                                        </table>
                                        <asp:HiddenField ID="HiddenField5" runat="server" />
                                        <asp:HiddenField ID="HiddenFieldWaitId" runat="server" />
                                    </div>
                                </div>

                            </div>
                        </div>
                    </div>

                    <div class="col-12" runat="server" visible="false" id="hidePatientAdmission">
                        <div class="card">
                            <div class="card-body">
                                <div class="panel-heading">
                                    <h4 class="panel-title"><b>PATIENT(S) CURRENTLY ON ADMISSION</b></h4>
                                </div>
                                <div class="panel-body">
                                    <div id="Div2" runat="server" class="grid-view table-responsive" style="height: auto; width: 100%">
                                        <asp:HiddenField ID="HiddenField3" runat="server" />
                                        <table id="tblEmpDetail" class="table table-striped table-bordered" style="width: 100%;">
                                            <tr class="altRow">
                                                <td><b>No.</b> </td>
                                                <td><b>Name</b> </td>
                                                <td><b>Ward</b> </td>
                                                <td><b>Room No.</b> </td>
                                                <td><b>Admission Date</b> </td>
                                                <td><b>Status</b> </td>
                                                <td style="width: 200px"><b>Action</b></td>
                                            </tr>
                                            <asp:ListView ID="grdPatientAdmission" runat="server" OnItemCommand="GridWaitingPat_ItemCommand">
                                                <ItemTemplate>
                                                    <tr class='<%# Convert.ToBoolean(Container.DataItemIndex % 2) ? "altRow" : "normalRow"  %> bg-dark text-white'>
                                                        <td>
                                                            <%#Container.DataItemIndex+1%>
                                                        </td>
                                                        <td>
                                                            <%#Eval("Name")%>
                                                        </td>
                                                        <td>
                                                            <%#Eval("Ward")%>
                                                        </td>
                                                        <td>
                                                            <%#Eval("RoomNo")%>
                                                        </td>
                                                        <td>
                                                            <%#Eval("WaitingDate")%>
                                                        </td>
                                                        <td>
                                                            <%#Eval("Status")%>
                                                        </td>
                                                        <td style="width: 200px;">
                                                            <asp:LinkButton ID="LinkButton1" runat="server" ForeColor="Blue" Font-Bold="true"
                                                                CommandArgument='<%# Bind("PatientInWaitID")%>' Text="View Admission History" CommandName="Edt"></asp:LinkButton>

                                                        </td>
                                                    </tr>
                                                </ItemTemplate>
                                                <EmptyDataTemplate>
                                                    No Patient on Admission
                                                </EmptyDataTemplate>
                                            </asp:ListView>
                                        </table>
                                    </div>
                                </div>

                            </div>
                        </div>
                    </div>


                    <%-- Patient Treatment History Begins --%>

                    <div class="modal fade" id="popupx" tabindex="-1" role="dialog" aria-labelledby="modalLabelLarge" aria-hidden="true" style="right: 0;">
                        <div class="modal-dialog modal-sm">
                            <div class="modal-content">
                                <div class="modal-header">
                                    <h4 class="modal-title" id="modalLabelLarge">PATIENT'S MEDICAL & TREATMENT HISTORY</h4>
                                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                                        <span aria-hidden="true">&times;</span>
                                    </button>
                                </div>


                                <div class="modal-body">
                                    <div class="panel-body">
                                        <div class="col-sm-12">
                                            <div class="panel-body">

                                                <div class="row">
                                                    <div id="pastmedicalhistoryid" runat="server" class="grid-view table-responsive" style="height: auto;" width="100%" visible="false">
                                                        <div class="panel-heading">
                                                            <h4 class="panel-title">PATIENT'S PAST MEDICAL HISTORY </h4>
                                                        </div>
                                                        <table id="tblEmpDetails" class="table table-striped table-bordered" style="width: 100%">
                                                            <tr class="altRow">

                                                                <td><b>Patient</b></td>
                                                                <td><b>You take Alcohol?</b></td>
                                                                <td><b>Are you Asthmatic?</b></td>
                                                                <td><b>COPD</b></td>
                                                                <td><b>Are you Epileptic?</b></td>
                                                                <td><b>Any History of High or Low Blood pressure?</b></td>
                                                                <td><b>Known Allergies?</b></td>
                                                                <td><b>Had Any Operation/Surgery?</b></td>
                                                                <td><b>Other Health Issues</b></td>
                                                                <td><b>Past Hospital Admission(s)</b></td>
                                                            </tr>
                                                            <asp:ListView ID="GridViewData" runat="server">
                                                                <ItemTemplate>
                                                                    <tr class='<%# Convert.ToBoolean(Container.DataItemIndex % 2) ? "altRow" : "normalRow" %>'>

                                                                        <td>
                                                                            <%#Eval("ContactName")%>
                                                                        </td>
                                                                        <td>
                                                                            <%#Eval("Alcohol")%>
                                                                        </td>
                                                                        <td>
                                                                            <%#Eval("Asthma")%>
                                                                        </td>
                                                                        <td>
                                                                            <%#Eval("COPD")%>
                                                                        </td>
                                                                        <td>
                                                                            <%#Eval("Epilepsy")%>
                                                                        </td>
                                                                        <td>
                                                                            <%#Eval("HBP")%>
                                                                        </td>
                                                                        <td>
                                                                            <%#Eval("KnownAlergy")%>
                                                                        </td>
                                                                        <td>
                                                                            <%#Eval("OperationSurgery")%>
                                                                        </td>
                                                                        <td>
                                                                            <%#Eval("Others")%>
                                                                        </td>
                                                                        <td>
                                                                            <%#Eval("PastHospitalAdmission")%>
                                                                        </td>

                                                                    </tr>
                                                                </ItemTemplate>
                                                                <EmptyDataTemplate>
                                                                    No data
                                                                </EmptyDataTemplate>
                                                            </asp:ListView>
                                                        </table>
                                                    </div>
                                                </div>
                                                <br />


                                                <div class="col-sm-12" runat="server" id="HideMedicalDetails" visible="false">
                                                    <div class="card">
                                                        <div class="card-body">
                                                            <div class="panel-heading">
                                                                <h4 class="panel-title">PATIENT'S CURRENT TREATMENT </h4>
                                                            </div>
                                                            <div class="panel-body">
                                                                <div class="col-sm-12">
                                                                    <div class="panel-body">
                                                                        <div class="row" runat="server" id="PatientHisDiv" visible="false">
                                                                            <div class="col-sm-12">
                                                                                <div class="table table-striped table-bordered responsive">

                                                                                    <asp:Repeater ID="Repeater1" runat="server">
                                                                                        <ItemTemplate>
                                                                                            <div runat="server" id="hidemainDiv" style="padding: 3px; font-size: 16px; font-weight: bolder; width: 100%; text-align: left;">
                                                                                                <span><%#Container.ItemIndex+1%>. </span>&nbsp;
                                                <asp:HiddenField ID="hidePatientVisitationId" Value='<%# Eval("PatientVisitRecordId") %>' runat="server" />
                                                                                                <asp:LinkButton ID="lblPatientVisitDesc" Font-Underline="false" runat="server" Font-Bold="true" ForeColor="White"
                                                                                                    CommandArgument='<%# Eval("PatientVisitRecordId") %>' Text='<%#DataBinder.Eval(Container.DataItem,"PatientVisitDesc") %>'
                                                                                                    Enabled="false"></asp:LinkButton>
                                                                                            </div>

                                                                                            <div class="col-sm-12" runat="server" id="ComplaintHisDiv" visible="false">
                                                                                                <asp:DataList ID="dlComplaintPatientHistory" Width="100%" runat="server" CssClass="grid-view table-responsive" CellSpacing="3">
                                                                                                    <ItemTemplate>
                                                                                                        <table id="tblEmpDetails" class="table table-striped table-bordered" style="width: 100%">
                                                                                                            <tr>
                                                                                                                <th colspan="3">
                                                                                                                    <span><%#Container.ItemIndex+1%>. </span>&nbsp;  <b><%# Eval("PatientVisitDesc") %></b>
                                                                                                                </th>
                                                                                                            </tr>
                                                                                                            <tr>
                                                                                                                <td>Patient Complaint(s)|Diagnoses :
                                                                                                                </td>
                                                                                                                <td><%# Eval("Complaints") %>, &nbsp; <%# Eval("ComplainsDescSecond") %> </td>
                                                                                                                <td><%# Eval("DiagnosisNote") %>  </td>
                                                                                                            </tr>
                                                                                                        </table>
                                                                                                    </ItemTemplate>
                                                                                                </asp:DataList>
                                                                                            </div>

                                                                                            <div class="col-sm-12" runat="server" id="TreatmentHisDiv" visible="false">
                                                                                                <asp:DataList ID="dlTreatmentPatientHistory" Width="100%" runat="server" CssClass="grid-view table-responsive" CellSpacing="3">
                                                                                                    <ItemTemplate>
                                                                                                        <table id="tblEmpDetails" class="table table-striped table-bordered" style="width: 100%">
                                                                                                            <tr>
                                                                                                                <th colspan="3">
                                                                                                                    <b><%# Eval("PatientVisitDesc") %></b>
                                                                                                                </th>
                                                                                                            </tr>
                                                                                                            <tr>
                                                                                                                <td>Treatment(s):
                                                                                                                </td>
                                                                                                                <td>
                                                                                                                    <%# Eval("TreatmentDesc")%>
                                                                                                                </td>
                                                                                                                <td>
                                                                                                                    <%# Eval("TreatmentDescrSecond")%>
                                                                                                                </td>
                                                                                                            </tr>
                                                                                                        </table>
                                                                                                    </ItemTemplate>
                                                                                                </asp:DataList>
                                                                                            </div>

                                                                                            <br />
                                                                                            <div class="col-sm-12" runat="server" id="LabHisDiv" visible="false">
                                                                                                <table id="tblEmpDetailsxx" class="table table-striped table-bordered" style="width: 100%">
                                                                                                    <tr class="altRow">
                                                                                                        <td colspan="6"><b>
                                                                                                            <label id="titleLaboratory" runat="server">Patient's Laboratory Test Record(s)</label></b></td>
                                                                                                    </tr>
                                                                                                    <tr class="altRow">
                                                                                                        <td><b>No.</b></td>
                                                                                                        <td><b>Patient Visitation</b></td>
                                                                                                        <td><b>Laboratory Specimen</b></td>
                                                                                                        <td><b>Lab Test</b></td>
                                                                                                        <td><b>Test Result</b></td>
                                                                                                        <td><b style="color: red">Payment Status</b></td>
                                                                                                    </tr>
                                                                                                    <asp:ListView ID="dlLabPatientHistory" runat="server">
                                                                                                        <ItemTemplate>
                                                                                                            <tr class='<%# Convert.ToBoolean(Container.DataItemIndex % 2) ? "altRow" : "normalRow" %>'>
                                                                                                                <td><%#Container.DataItemIndex+1%></td>
                                                                                                                <td>
                                                                                                                    <%#Eval("PatientVisitDesc")%>
                                                                                                                </td>
                                                                                                                <td>
                                                                                                                    <%#Eval("LaboratorySpecimen")%>
                                                                                                                </td>
                                                                                                                <td>
                                                                                                                    <%#Eval("Labtestname")%>
                                                                                                                </td>
                                                                                                                <td>
                                                                                                                    <%#Eval("Testresult")%>
                                                                                                                </td>
                                                                                                                <td style="color: blue; font-weight: bold">
                                                                                                                    <%#Eval("PaymentStatus")%>
                                                                                                                </td>

                                                                                                            </tr>
                                                                                                        </ItemTemplate>
                                                                                                        <EmptyDataTemplate>
                                                                                                            No data
                                                                                                        </EmptyDataTemplate>
                                                                                                    </asp:ListView>
                                                                                                </table>
                                                                                            </div>
                                                                                            <div class="col-sm-12" runat="server" id="PrescriptionHisDiv" visible="false">
                                                                                                <table id="tblEmpDetailsxxc" class="table table-striped table-bordered" style="width: 100%">
                                                                                                    <tr class="altRow">
                                                                                                        <td colspan="5"><b>
                                                                                                            <label id="titlePrescription" runat="server">Patient's Prescription Record(s)</label></b></td>
                                                                                                    </tr>
                                                                                                    <tr class="altRow">
                                                                                                        <td><b>No.</b></td>
                                                                                                        <td><b>Patient Visitation</b></td>
                                                                                                        <td><b>Drug Name</b></td>
                                                                                                        <td><b>Prescription</b></td>
                                                                                                        <td><b style="color: red">Payment Status</b></td>
                                                                                                    </tr>
                                                                                                    <asp:ListView ID="dlPrescriptionPatientHistory" runat="server">
                                                                                                        <ItemTemplate>
                                                                                                            <tr class='<%# Convert.ToBoolean(Container.DataItemIndex % 2) ? "altRow" : "normalRow" %>'>
                                                                                                                <td><%#Container.DataItemIndex+1%></td>
                                                                                                                <td>
                                                                                                                    <%#Eval("PatientVisitDesc")%>
                                                                                                                </td>

                                                                                                                <td>
                                                                                                                    <%#Eval("DrusDescription")%>
                                                                                                                </td>
                                                                                                                <td>
                                                                                                                    <%#Eval("Prescription")%>
                                                                                                                </td>
                                                                                                                <td style="color: blue; font-weight: bold">
                                                                                                                    <%#Eval("PaymentStatus")%>
                                                                                                                </td>
                                                                                                            </tr>
                                                                                                        </ItemTemplate>
                                                                                                        <EmptyDataTemplate>
                                                                                                            No data
                                                                                                        </EmptyDataTemplate>
                                                                                                    </asp:ListView>
                                                                                                </table>
                                                                                            </div>

                                                                                        </ItemTemplate>
                                                                                    </asp:Repeater>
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


                    <%-- Patient Treatment History Ends --%>


                    <div class="col-sm-12">
                        <div class="card">
                            <div class="card-body">
                                <div class="row">
                                    <div class="col-sm-6">
                                        <div class="form-group">
                                            <label>Search Patient by Name or UHID</label>
                                            <asp:TextBox ID="txtSearch" class="form-control" runat="server" Width="100%"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-sm-6">
                                        <div class="form-group">
                                            <label style="color: red;">Click to Select Date for Past Visitations Only</label>

                                            <asp:TextBox ID="txtSearchDate" runat="server" class="form-control" TextMode="Date"></asp:TextBox>
                                        </div>
                                    </div>

                                </div>

                                <%--<asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server"
        ValidationExpression="[a-zA-Z0-9 ]*$" SetFocusOnError="true" EnableClientScript="true" ErrorMessage="Only alphabets or numbers required" ForeColor="Red" ControlToValidate="txtSearch"></asp:RegularExpressionValidator>--%>
                                <asp:HiddenField ID="hfStaffId" runat="server" />
                                <br />
                                <asp:Button ID="Button1" runat="server" CausesValidation="false" OnClick="Submit" class="btn btn-info" Text="Search" />
                                <asp:Button ID="btnHistory" runat="server" Visible="false" CausesValidation="false" OnClick="btnHistory_Click" class="btn btn-primary" Text="View Treatment History" />
                            </div>
                        </div>
                    </div>

                    <div class="col-sm-12" runat="server" id="PatdetailsDiv" visible="true">
                        <div class="card" runat="server" id="MainDiv" visible="true">
                            <div class="col-sm-12">
                                <div class="card-body">
                                    <div class="row">
                                        <div class="col-sm-6">
                                            <div class="form-group">
                                                <label>Name of Patient</label>
                                                <asp:DropDownList ID="ddlPatientName" class="form-control" runat="server" Enabled="false"></asp:DropDownList>
                                            </div>
                                        </div>

                                        <div class="col-sm-6" runat="server" visible="false" id="HidePatientVisit">
                                            <div class="form-group">
                                                <label>Patient Visitation </label>
                                                <asp:DropDownList ID="ddlPatientVisitation" runat="server" class="form-control"></asp:DropDownList>
                                            </div>
                                        </div>
                                        <div class="col-sm-3">
                                            <div class="form-group">
                                                <label>Patient Category</label>
                                                <asp:DropDownList ID="ddlPatientCat" class="form-control" runat="server" Enabled="false"></asp:DropDownList>
                                            </div>
                                        </div>


                                        <div class="col-sm-3">
                                            <div class="form-group">
                                                <label>Date of Birth</label>
                                                <asp:TextBox ID="txtDOB" class="form-control" runat="server" ReadOnly="true"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col-sm-2">
                                            <div class="form-group">
                                                <label>Age</label>
                                                <asp:TextBox ID="txtAge" class="form-control" runat="server" ReadOnly="true"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col-sm-2">
                                            <div class="form-group">
                                                <label>Gender</label>
                                                <asp:TextBox ID="txtGender" class="form-control" runat="server" ReadOnly="true"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col-sm-2">
                                            <div class="form-group">
                                                <label>Care Type </label>
                                                <asp:DropDownList ID="ddlPatientCareType" runat="server" class="form-control">
                                                    <asp:ListItem>Select Patient Care Type</asp:ListItem>
                                                    <asp:ListItem Value="Inpatient">In-Patient</asp:ListItem>
                                                    <asp:ListItem Value="Outpatient">Out-Patient</asp:ListItem>
                                                </asp:DropDownList>

                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                    <p style="color: #FF0000; text-align: center">
                        <asp:Label ID="lblMessage" runat="server" Style="color: #FF0000"></asp:Label>
                    </p>

                    <asp:HiddenField ID="HiddenFieldVitals" runat="server" />
                    <asp:HiddenField ID="HiddenFieldComplaint" runat="server" />
                    <asp:HiddenField ID="HiddenFieldLabrequest" runat="server" />
                    <asp:HiddenField ID="HiddenFieldTreatment" runat="server" />
                    <asp:HiddenField ID="HiddenFieldPrescription" runat="server" />

                    <%--  Patient Vitals/Visitation Starts Here--%>
                    <div class="col-sm-12">
                        <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Always">
                            <ContentTemplate>
                                <div class="card panel-wrap panel panel-default">
                                    <div class="col-sm-12">
                                        <div class="card-body">
                                            <div class="card-heading clickable panel-collapsed">
                                                <h4 class="title  float-left">Patient Vitals</h4>
                                                <span class="float-right "><i class="fa fa-caret-down"></i></span>
                                                <div style="clear: both"></div>
                                            </div>
                                            <div class="row">
                                                <div class="col-sm-3" runat="server">
                                                    <div class="form-group">
                                                        <label>Consultation Type  </label>
                                                        <asp:DropDownList ID="ddlConsultationVisitType" runat="server" class="form-control">
                                                            <asp:ListItem>Select Consultation Type</asp:ListItem>
                                                            <asp:ListItem Value="DAY 1">DAY 1</asp:ListItem>
                                                            <asp:ListItem Value="REVIEW">REVIEW</asp:ListItem>
                                                            <asp:ListItem Value="SUBSEQUENT REVIEWS">SUBSEQUENT REVIEWS</asp:ListItem>
                                                        </asp:DropDownList>

                                                    </div>
                                                </div>
                                                <div class="col-sm-3">
                                                    <div class="form-group">
                                                        <label style="color: red; font-weight: bold;" runat="server" id="lblStatus">Consultation Fee Status </label>
                                                        <asp:DropDownList ID="ddlPayStatus" runat="server" class="form-control">
                                                            <asp:ListItem Value="Billed">Billed</asp:ListItem>
                                                            <asp:ListItem Value="Paid">Paid</asp:ListItem>
                                                            <asp:ListItem Value="HMO Cleared">HMO Cleared</asp:ListItem>
                                                            <asp:ListItem Value="HMO Uncleared">HMO Uncleared</asp:ListItem>
                                                            <asp:ListItem Value="Not Billable">Not Billable</asp:ListItem>
                                                        </asp:DropDownList>
                                                    </div>
                                                </div>
                                                <div class="col-sm-3">
                                                    <div class="form-group">
                                                        <label>Front Desk Remark </label>
                                                        <asp:TextBox ID="txtFrontdeskRemark" runat="server" class="form-control" AutoComplete="Off"></asp:TextBox>

                                                    </div>
                                                </div>

                                                <div class="col-sm-3" runat="server">
                                                    <div class="form-group">
                                                        <label>Consulation Billing Type</label>
                                                        <asp:DropDownList ID="ddlConsulationType" runat="server" class="form-control"></asp:DropDownList>

                                                    </div>
                                                </div>
                                                <div class="col-sm-3" runat="server" id="HideFamilyMember" visible="false">
                                                    <div class="form-group">
                                                        <label>Payment Made By</label>
                                                        <asp:TextBox ID="txtFamilyMember" runat="server" class="form-control" AutoComplete="Off"></asp:TextBox>

                                                    </div>
                                                </div>
                                                <div class="col-sm-3" runat="server" id="HidePreviousPyament" visible="false">
                                                    <div class="form-group">
                                                        <label>Payment Amount</label>
                                                        <asp:Label ID="txtPreviousPyament" runat="server" class="form-control" AutoComplete="Off"></asp:Label>


                                                    </div>
                                                </div>

                                                <div class="col-sm-3" runat="server" id="HideLastVisit" visible="false">
                                                    <div class="form-group">
                                                        <label>Payment Date </label>
                                                        <asp:Label ID="txtLastVisit" runat="server" class="form-control" AutoComplete="Off"></asp:Label>


                                                    </div>
                                                </div>
                                                <div class="col-sm-3" runat="server" id="HideRemainingDays" visible="false">
                                                    <div class="form-group">
                                                        <label>Payment Validity</label>
                                                        <asp:Label ID="txtRemainingDays" runat="server" class="form-control" AutoComplete="Off"></asp:Label>

                                                    </div>
                                                </div>

                                                <div class="col-sm-4" runat="server">
                                                    <div class="form-group">
                                                        <label>Doctor to See</label>
                                                        <asp:DropDownList ID="ddlDoctor" runat="server" class="form-control"></asp:DropDownList>

                                                    </div>
                                                </div>


                                                <div class="col-sm-2">
                                                    <div class="form-group">
                                                        <label>Patient Type</label>
                                                        <asp:DropDownList ID="ddlPatientType" runat="server" class="form-control" AutoComplete="Off"></asp:DropDownList>
                                                    </div>
                                                </div>
                                                <div class="col-sm-6">
                                                    <div class="form-group">
                                                        <label>Description</label>
                                                        <asp:TextBox ID="txtDescription" runat="server" class="form-control" AutoComplete="Off"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </div>

                                            <div class="row">
                                                <div class="col-sm-3">
                                                    <div class="form-group">
                                                        <label>Visit Date</label>
                                                        <asp:TextBox ID="txtVisitDate" runat="server" class="form-control" AutoComplete="Off" AutoPostBack="true" OnTextChanged="txtVisitDate_TextChanged"></asp:TextBox>
                                                        <ajaxToolkit:CalendarExtender ID="CalendarExtender1" runat="server"
                                                            Format="yyyy-MM-dd" PopupButtonID="txtVisitDate" CssClass="Calendar"
                                                            TargetControlID="txtVisitDate">
                                                        </ajaxToolkit:CalendarExtender>
                                                    </div>
                                                </div>
                                                <div class="col-sm-3">
                                                    <div class="form-group">
                                                        <label>Visit Time</label>
                                                        <asp:TextBox ID="txtVisitTime" runat="server" class="form-control" AutoComplete="Off"></asp:TextBox>
                                                    </div>
                                                </div>


                                                <div class="col-sm-3">
                                                    <div class="form-group">
                                                        <label>Weight(kg)</label>
                                                        <asp:TextBox ID="txtPatientWeight" runat="server" class="form-control" AutoComplete="Off"></asp:TextBox>

                                                    </div>
                                                </div>
                                                <div class="col-sm-3">
                                                    <div class="form-group">
                                                        <label>Height(cm)</label>
                                                        <asp:TextBox ID="txtPatientHeight" runat="server" class="form-control" AutoComplete="Off"></asp:TextBox>

                                                    </div>
                                                </div>

                                                <div class="col-sm-3">
                                                    <div class="form-group">
                                                        <label>Temperature(°C)</label>
                                                        <asp:TextBox ID="txtPatientTem" runat="server" class="form-control" AutoComplete="Off" Display="Dynamic"></asp:TextBox>

                                                    </div>
                                                </div>
                                                <div class="col-sm-3">
                                                    <div class="form-group">
                                                        <label>Blood Pressure(mm Hg)</label>
                                                        <asp:TextBox ID="txtPatientBp" runat="server" class="form-control" AutoComplete="Off"></asp:TextBox>
                                                    </div>
                                                </div>


                                                <div class="col-sm-3">
                                                    <div class="form-group">
                                                        <label>Pulse Rate(b/m)</label>
                                                        <asp:TextBox ID="txtPulseRate" runat="server" class="form-control" AutoComplete="Off"></asp:TextBox>
                                                    </div>
                                                </div>
                                                <div class="col-sm-3">
                                                    <div class="form-group">
                                                        <label>Respiratory Rate(c/m)</label>
                                                        <asp:TextBox ID="txtRespRate" runat="server" class="form-control" AutoComplete="Off"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </div>


                                            <div class="row" runat="server" id="hidefollowupVitals" visible="false">
                                                <div class="panel-heading col-sm-12">
                                                    <h4 class="panel-title">PATIENT'S FOLLOWUP VITALS</h4>
                                                </div>
                                                <div class="col-sm-12">
                                                    <table id="tblListOfPatientVitals" class="table table-striped table-bordered" style="width: 100%">
                                                        <tr>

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

                                                        <asp:ListView ID="grdPatientRecords" runat="server">
                                                            <ItemTemplate>
                                                                <tr>
                                                                    <td>
                                                                        <asp:TextBox ID="txtPatientTem1" placeholder="Patient's Temperature" runat="server" AutoComplete="off" class="form-control" />
                                                                        <asp:HiddenField ID="PatientVisitRecordFollowupId" runat="server" Value='<%# Eval("PatientVisitRecordFollowupId")%>' />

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
                                                                        <asp:TextBox ID="txtVisitTime1" runat="server" AutoComplete="off" class="form-control" />
                                                                    </td>
                                                                </tr>
                                                            </ItemTemplate>
                                                        </asp:ListView>
                                                        <tr runat="server" visible="false">
                                                            <td colspan="5" style="text-align: right;">
                                                                <button id="Button2" class="btn btn-info fa fa-plus" onserverclick="ButtonAdd_Click" causesvalidation="false" runat="server">&nbsp;Add more vitals&nbsp;</button>

                                                            </td>
                                                        </tr>
                                                    </table>
                                                </div>
                                            </div>

                                            <div class="row">
                                                <div class="col-sm-6">
                                                    <div class="clearfix"></div>
                                                    <asp:Button ID="btnSubmitVisitation" runat="server" class="btn btn-info" Text="Submit" OnClick="btnSubmitVisitation_Click" Visible="False" />
                                                    <asp:HiddenField ID="PatientVisitationIdHide" runat="server" />
                                                    &nbsp;&nbsp;&nbsp;
                                    
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>


                    <%--  Patient Vitals Ends Here--%>


                    <%--  Patient Complaint Starts Here--%>

                    <div class="col-sm-12">
                        <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Always">
                            <ContentTemplate>
                                <div class="card panel-wrap panel panel-default">
                                    <div class="col-sm-12">
                                        <div class="card-body">
                                            <div id="ComplaintId" runat="server" class="panel-heading clickable panel-collapse">
                                                <h4 class="title  float-left">Patient Complaint & Treatment</h4>
                                                <span class="float-right "><i class="fa fa-caret-down"></i></span>
                                                <div style="clear: both"></div>
                                            </div>

                                            <div class="row">
                                                <%-- <div class="row">
                                     <div id="Div2" runat="server" class="grid-view table-responsive" style="height: auto; width: 100%;">
                                        <asp:HiddenField ID="HiddenField3" runat="server" />
                                        <table id="tblEmpDetailsComplaint" class="table table-striped table-bordered" style="width: 100%">
                                            <tr class="altRow">
                                                <td><b>S/N</b> </td>
                                                <td><b>Patient Complaint</b> </td>
                                                <td><b>Presumptive Diagnosis</b> </td>
                                                 <td><b>Treatment Description</b> </td>
                                                <td runat="server" visible="false"><b>Action</b> </td>
                                            </tr>
                                             <asp:ListView ID="gvComplaintsPrev" runat="server"   Visible="false" >
                                                <ItemTemplate>
                                                    <tr class='<%# Convert.ToBoolean(Container.DataItemIndex % 2) ? "altRow" : "normalRow" %>'>
                                                        <td>
                                                           <%#Container.DataItemIndex+1%>
                                                        </td>
                                                        <td>
                                                <asp:TextBox ID="txtComplainDescription" runat="server" OnTextChanged="txtComplainDescription_TextChanged"
                                                    TextMode="MultiLine" class="form-control" AutoComplete="Off"></asp:TextBox>
                                           </td>
                                                        <td>
                                                <asp:TextBox ID="txtdynogsis" runat="server"
                                                    TextMode="MultiLine" class="form-control" AutoComplete="Off"></asp:TextBox>
                                            </td>
                                                        <td>
                                                <asp:TextBox ID="txtTreatmentDesc" runat="server" class="form-control" TextMode="MultiLine" AutoComplete="Off" OnTextChanged="txtTreatmentDesc_TextChanged"></asp:TextBox>
                                            </td>
                                                        </tr>
                                          </ItemTemplate>
                                                
                                            </asp:ListView>
                                            <%-- Add New Prescription Record -->
                                            <asp:ListView ID="gvComplaints" runat="server" OnItemDataBound="gvgvComplaints_ItemDataBound"  OnItemCommand="gvComplaints_ItemCommand" OnItemCreated="gv_ItemCreated">
                                                <ItemTemplate>
                                                    <tr class='<%# Convert.ToBoolean(Container.DataItemIndex % 2) ? "altRow" : "normalRow" %>'>
                                                        <td>
                                                           <%# Eval("RowNumberId") %>
                                                        </td>

                                                       <td >
                                                <asp:TextBox ID="txtComplainDescription" runat="server" OnTextChanged="txtComplainDescription_TextChanged"
                                                    TextMode="MultiLine" class="form-control" AutoComplete="Off"></asp:TextBox>
                                                           <asp:HiddenField ID="txtComplaintid" runat="server" Value='<%# Eval("ComplaintId") %>' />
                                           </td>
                                                        <td >
                                                <asp:TextBox ID="txtdynogsis" runat="server" TextMode="MultiLine" class="form-control" AutoComplete="Off"></asp:TextBox>
                                            </td>
                                                        <td >
                                                <asp:TextBox ID="txtTreatmentDesc" runat="server" class="form-control" TextMode="MultiLine" AutoComplete="Off" OnTextChanged="txtTreatmentDesc_TextChanged"></asp:TextBox>
                                                            <asp:HiddenField ID="txtTreatmentid" runat="server" Value='<%# Eval("TreatmentId") %>' />
                                            </td>
                                                         <td runat="server" visible="false">
                                                        <asp:ImageButton ToolTip="Remove record." OnClientClick="javascript:return confirm('Are you sure to remove record?')" ID="imgBtnDelete" CommandName="Del"  runat="server" ImageUrl="../Image/delete1.png"></asp:ImageButton>
                                                             </td>
                                                    </tr>

                                                </ItemTemplate>
                                                
                                            </asp:ListView>
                                            <tr>
                                                <td colspan="4" style="text-align: right;">
                                                    <asp:Button ID="btnNewComplaint" CssClass="btn btn-success" OnClick="ButtonAdd_Click" CausesValidation="false" runat="server" Text="Add New Row" /></td>
                                            </tr>
                                        </table>
                                                        
                                    </div>--%>
                                            </div>
                                            <div class="row">
                                                <div class="col-sm-12">
                                                    <div class="form-group">
                                                        <label>Patient Complaint</label>
                                                        <asp:TextBox ID="txtComplainDescription" runat="server" AutoPostBack="true" OnTextChanged="txtComplainDescription_TextChanged"
                                                            TextMode="MultiLine" class="form-control" AutoComplete="Off"></asp:TextBox>
                                                    </div>
                                                </div>

                                                <div class="col-sm-12">
                                                    <div class="form-group">
                                                        <label>Physical Examination</label>
                                                        <asp:TextBox ID="txtPhysicalExamination" runat="server"
                                                            TextMode="MultiLine" class="form-control" AutoComplete="Off"></asp:TextBox>
                                                    </div>
                                                </div>

                                                <div class="col-sm-12">
                                                    <div class="form-group">
                                                        <label>Presumptive Diagnosis</label>
                                                        <asp:TextBox ID="txtdynogsis" runat="server"
                                                            TextMode="MultiLine" class="form-control" AutoComplete="Off"></asp:TextBox>
                                                    </div>
                                                </div>

                                                <div class="col-sm-12">
                                                    <div class="form-group">
                                                        <label>Treatment Description</label>
                                                        <asp:TextBox ID="txtTreatmentDesc" runat="server" class="form-control" TextMode="MultiLine" AutoComplete="Off" OnTextChanged="txtTreatmentDesc_TextChanged" AutoPostBack="true"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </div>

                                            <div class="row" runat="server" visible="false" id="hideSecondRow">
                                                <div class="col-sm-6">
                                                    <div class="form-group">
                                                        <label>Additional Complaint/Diagnoses</label>
                                                        <asp:TextBox ID="txtComplainDescription2" runat="server"
                                                            TextMode="MultiLine" class="form-control" AutoComplete="Off"></asp:TextBox>
                                                    </div>
                                                </div>
                                                <div class="col-sm-6">
                                                    <div class="form-group">
                                                        <label>Treatment Description</label>
                                                        <asp:TextBox ID="txtTreatmentDesc2" runat="server"
                                                            TextMode="MultiLine" class="form-control" AutoComplete="Off"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </div>

                                            <div class="row">

                                                <div class="col-sm-6">
                                                    <div class="form-group">

                                                        <label>Treated By</label>
                                                        <asp:DropDownList ID="ddlTreatedBy" runat="server" class="form-control"></asp:DropDownList>
                                                        <asp:Label ID="idcompid" runat="server" Visible="False"></asp:Label>
                                                    </div>
                                                </div>
                                                <div class="col-sm-3">
                                                    <div class="form-group">
                                                        <label>Date</label>
                                                        <asp:TextBox ID="txtComplainDate" runat="server" class="form-control" AutoComplete="Off"></asp:TextBox>
                                                    </div>
                                                </div>
                                                <div class="col-sm-3" runat="server" id="NewDiagnoseButton" visible="true">
                                                    <div class="form-group">
                                                        <br />
                                                        <asp:Button ID="btnNewComplaint" CssClass="btn btn-nfo" OnClick="btnNewComplaint_Click" CausesValidation="false" runat="server" Text="Add New Diagnoses" />
                                                    </div>
                                                </div>

                                            </div>
                                        </div>
                                    </div>
                                </div>
                                </div>

                                <div class="clearfix"></div>
                                <asp:Button ID="btnSubmitComplaint" runat="server" CausesValidation="true" Text="Submit" class="btn btn-info" OnClick="btnSubmitComplaint_Click" Visible="False" />
                            </ContentTemplate>
                        </asp:UpdatePanel>
                        <div class="row" runat="server" visible="false">
                            <div class="col-sm-6">
                                <div class="clearfix"></div>
                                <asp:TextBox ID="txtRemark" runat="server" class="form-control" TextMode="MultiLine" AutoComplete="Off"></asp:TextBox>
                                <asp:Button ID="btnSubmitTreatment" runat="server" class="btn btn-info" Text="Submit" OnClick="btnSubmitTreatment_Click" Visible="False" />
                                &nbsp;&nbsp;&nbsp;
                                    
                            </div>
                        </div>
                    </div>
                    <%--  Patient Complaint Ends Here--%>


                    <%--  Patient Laboratory Test Request Starts Here--%>
                    <div class="col-sm-12">
                        <asp:UpdatePanel ID="UpdatePanel3" runat="server" UpdateMode="Always">
                            <ContentTemplate>
                                <div class="card panel-wrap panel panel-default">
                                    <div class="col-sm-12">
                                        <div class="card-body">
                                            <div id="collapse" runat="server" class="panel-heading clickable panel-collapse">
                                                <div class="title  float-left">Laboratory Test Request</div>
                                                <span class="float-right "><i class="fa fa-caret-down"></i></span>
                                                <div style="clear: both"></div>
                                            </div>
                                            <div class="row">
                                                <div class="col-sm-3">
                                                    <div class="form-group">
                                                        <label>Requesting Doctor</label>
                                                        <asp:DropDownList ID="ddlDoct" runat="server" class="form-control"></asp:DropDownList>
                                                    </div>
                                                </div>
                                                <div class="col-sm-3" runat="server" id="hideLabScientist" visible="false">
                                                    <div class="form-group">
                                                        <label>Lab Scientist Name</label>
                                                        <asp:DropDownList ID="ddlLabTechName" runat="server" class="form-control"></asp:DropDownList>
                                                    </div>
                                                </div>


                                                <div class="col-sm-3">
                                                    <div class="form-group">
                                                        <label>Result Out Date </label>
                                                        <asp:TextBox ID="txtresultoutdate" runat="server" AutoComplete="Off" class="form-control"></asp:TextBox>
                                                        <ajaxToolkit:CalendarExtender ID="CalendarExtender5" runat="server"
                                                            Format="yyyy-MM-dd" PopupButtonID="txtresultoutdate" CssClass="Calendar"
                                                            TargetControlID="txtresultoutdate">
                                                        </ajaxToolkit:CalendarExtender>

                                                    </div>
                                                </div>

                                                <div class="col-sm-3">
                                                    <div class="form-group">
                                                        <label>Lab Scientist Remark</label>

                                                        <asp:TextBox ID="txtLabTechRemark" runat="server" class="form-control" AutoComplete="Off"></asp:TextBox>

                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>


                                    <asp:Label ID="hideId" runat="server" Visible="False"></asp:Label>

                                    <div class="col-sm-12" id="cloth" runat="server" visible="true">
                                        <div class="panel-body">
                                            <div id="grid1" runat="server" class="grid-view table-responsive" style="height: auto; width: 100%">
                                                <div id="gvLabTestRequestPrevDiv" runat="server" visible="false">
                                                </div>
                                                <asp:HiddenField ID="hfSelectedRecord" runat="server" />
                                                <table id="tblEmpDetailsLabTest" class="table table-striped table-bordered" style="width: 100%">
                                                    <tr class="altRow">
                                                        <td><b>S/N</b> </td>
                                                        <td style="color: red"><b>Lab Specimen</b> </td>
                                                        <td runat="server" visible="false"><b>Any Other Specimen?</b> </td>
                                                        <td><b>Lab Category</b> </td>
                                                        <td><b>Lab Test Name</b> </td>
                                                        <td><b>Lab Center Name</b> </td>
                                                        <td><b>Result Doc.</b> </td>
                                                        <td><b>Test Result</b> </td>
                                                        <td runat="server" id="blinkId1" visible="false"><b></b></td>
                                                        <td runat="server" visible="false"><b>Action</b> </td>
                                                    </tr>
                                                    <%-- Pull and Bind Existing Records --%>
                                                    <asp:ListView ID="gvLabTestRequestPrev" runat="server" OnItemDataBound="gvLabTestRequest_ItemDataBound" OnItemCommand="GridLabTestRequest_ItemCommand" OnItemCreated="gv_ItemCreated" Visible="false">
                                                        <ItemTemplate>
                                                            <tr class='<%# Convert.ToBoolean(Container.DataItemIndex % 2) ? "altRow" : "normalRow" %>'>
                                                                <td>
                                                                    <%#Container.DataItemIndex+1%>
                                                                    <asp:HiddenField ID="RowId" runat="server" Value='<%# Eval("LabTestRequestId") %>'></asp:HiddenField>
                                                                </td>
                                                                <td>
                                                                    <asp:HiddenField ID="lblspecimen" runat="server" Value='<%# Eval("LabSpecimenId") %>'></asp:HiddenField>
                                                                    <asp:DropDownList ID="ddlspecimen" AutoPostBack="false" OnSelectedIndexChanged="ddlspecimen_SelectedIndexChanged" Height="40px" Width="150px" runat="server"></asp:DropDownList>
                                                                </td>
                                                                <td runat="server" visible="false">
                                                                    <asp:TextBox ID="txtSpec" runat="server" class="form-control" AutoComplete="Off"></asp:TextBox>
                                                                </td>
                                                                <td>

                                                                    <asp:UpdatePanel ID="UpdatePanel5" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
                                                                        <ContentTemplate>
                                                                            <asp:HiddenField ID="lbllabcatx" runat="server" Value='<%# Eval("LaboratoryCategoryId") %>'></asp:HiddenField>
                                                                            <asp:DropDownList ID="ddllabcatx" Height="40px" Width="150px" AutoPostBack="true" OnSelectedIndexChanged="ddllabcat_SelectedIndexChanged" runat="server" class="form-control"></asp:DropDownList>
                                                                        </ContentTemplate>
                                                                        <Triggers>
                                                                            <asp:AsyncPostBackTrigger ControlID="ddllabcatx" EventName="SelectedIndexChanged" />
                                                                        </Triggers>
                                                                    </asp:UpdatePanel>

                                                                </td>

                                                                <td>
                                                                    <asp:HiddenField ID="lbllabname" runat="server" Value='<%# Eval("LaboratoryNameId") %>'></asp:HiddenField>
                                                                    <asp:DropDownList ID="ddllabname" Height="40px" Width="150px" runat="server" class="form-control"></asp:DropDownList>
                                                                </td>
                                                                <td>
                                                                    <asp:DropDownList ID="ddllabcenter" Height="40px" Width="150px" runat="server" class="form-control">
                                                                        <asp:ListItem Value="">Select Center</asp:ListItem>
                                                                        <asp:ListItem>Hospital Lab</asp:ListItem>
                                                                        <asp:ListItem>External Center</asp:ListItem>
                                                                    </asp:DropDownList>
                                                                </td>

                                                                <td>
                                                                    <asp:LinkButton runat="server" ID="LinkButton1" CommandName="dwn" Enabled="false" CommandArgument='<%#Eval("UploadUrl1")%>' Text="Click to Download"></asp:LinkButton>
                                                                </td>

                                                                <td>
                                                                    <asp:LinkButton runat="server" ID="LinkButton2" CommandName="view" Enabled="false" CommandArgument='<%#Eval("newReqId")%>' Text="View Result"></asp:LinkButton>
                                                                    &nbsp;&nbsp; 
                                                            <asp:HiddenField ID="HiddenPatId" runat="server" Value='<%# Eval("PatientId") %>'></asp:HiddenField>
                                                                    <asp:HiddenField ID="HiddenReqId" runat="server" Value='<%# Eval("LabTestRequestId") %>'></asp:HiddenField>
                                                                    <asp:HiddenField ID="HiddenPatVId" runat="server" Value='<%# Eval("PatientVisitRecordId") %>'></asp:HiddenField>
                                                                </td>

                                                                <td runat="server" id="blinkId1" visible="false">
                                                                    <img src="/Image/Attention.gif" />
                                                                </td>
                                                                <td runat="server" visible="false">
                                                                    <asp:ImageButton ToolTip="Remove record." OnClientClick="javascript:return confirm('Are you sure to remove record?')" ID="imgBtnDelete" CommandName="Del" runat="server" ImageUrl="../Image/delete1.png"></asp:ImageButton>
                                                                </td>
                                                            </tr>

                                                        </ItemTemplate>
                                                        <EmptyDataTemplate>
                                                            No data
                                                        </EmptyDataTemplate>
                                                    </asp:ListView>
                                                    <%-- Add New Rows  - Listiview --%>
                                                    <asp:ListView ID="gvLabTestRequest" runat="server" OnItemDataBound="gvLabTestRequest_ItemDataBound" OnItemCommand="GridLabTestRequest_ItemCommand" OnItemCreated="gv_ItemCreated">
                                                        <ItemTemplate>
                                                            <tr class='<%# Convert.ToBoolean(Container.DataItemIndex % 2) ? "altRow" : "normalRow" %>'>
                                                                <td>
                                                                    <%# Eval("RowNumber")%>

                                                                    <asp:HiddenField ID="RowId" runat="server" Value='<%# Eval("LabTestRequestId") %>'></asp:HiddenField>
                                                                </td>
                                                                <td>
                                                                    <asp:HiddenField ID="lblspecimen" runat="server" Value='<%# Eval("LabSpecimenId") %>'></asp:HiddenField>
                                                                    <asp:DropDownList ID="ddlspecimen" AutoPostBack="false" OnSelectedIndexChanged="ddlspecimen_SelectedIndexChanged" Height="40px" Width="150px" runat="server" class="form-control"></asp:DropDownList>
                                                                </td>
                                                                <td runat="server" visible="false">
                                                                    <asp:TextBox ID="txtSpec" runat="server" class="form-control" AutoComplete="Off"></asp:TextBox>
                                                                </td>
                                                                <td>

                                                                    <asp:UpdatePanel ID="UpdatePanel3" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="false">
                                                                        <ContentTemplate>
                                                                            <asp:HiddenField ID="lbllabcat" runat="server" Value='<%# Eval("LaboratoryCategoryId") %>'></asp:HiddenField>
                                                                            <asp:DropDownList ID="ddllabcat" Height="40px" Width="150px" AutoPostBack="true" OnSelectedIndexChanged="ddllabcat_SelectedIndexChanged" runat="server" class="form-control"></asp:DropDownList>
                                                                        </ContentTemplate>
                                                                        <Triggers>
                                                                            <asp:AsyncPostBackTrigger ControlID="ddllabcat" EventName="SelectedIndexChanged" />
                                                                        </Triggers>
                                                                    </asp:UpdatePanel>

                                                                </td>

                                                                <td>
                                                                    <asp:HiddenField ID="lbllabname" runat="server" Value='<%# Eval("LaboratoryNameId") %>'></asp:HiddenField>
                                                                    <asp:DropDownList ID="ddllabname" Height="40px" Width="150px" runat="server" class="form-control"></asp:DropDownList>
                                                                </td>
                                                                <td>
                                                                    <asp:DropDownList ID="ddllabcenter" Height="40px" Width="150px" runat="server" class="form-control">
                                                                        <asp:ListItem Value="">Select Center</asp:ListItem>
                                                                        <asp:ListItem>Hospital Lab</asp:ListItem>
                                                                        <asp:ListItem>External Center</asp:ListItem>
                                                                    </asp:DropDownList>
                                                                </td>

                                                                <td>
                                                                    <asp:LinkButton runat="server" ID="LinkButton1" CommandName="dwn" Enabled="false" CommandArgument='<%#Eval("UploadUrl1")%>' Text="Click to Download"></asp:LinkButton>
                                                                </td>

                                                                <td>
                                                                    <asp:LinkButton runat="server" ID="LinkButton2" CommandName="view" Enabled="false" CommandArgument='<%#Eval("newReqId")%>' Text="View Result"></asp:LinkButton>
                                                                    &nbsp;&nbsp; 
                                                            <asp:HiddenField ID="HiddenPatId" runat="server" Value='<%# Eval("PatientId") %>'></asp:HiddenField>
                                                                    <asp:HiddenField ID="HiddenReqId" runat="server" Value='<%# Eval("LabTestRequestId") %>'></asp:HiddenField>
                                                                    <asp:HiddenField ID="HiddenPatVId" runat="server" Value='<%# Eval("PatientVisitRecordId") %>'></asp:HiddenField>
                                                                </td>

                                                                <td runat="server" id="blinkId1" visible="false">
                                                                    <img src="/Image/Attention.gif" />
                                                                </td>
                                                                <td runat="server" visible="false">
                                                                    <asp:ImageButton ToolTip="Remove record." OnClientClick="javascript:return confirm('Are you sure to remove record?')" ID="imgBtnDelete" CommandName="Del" runat="server" ImageUrl="../Image/delete1.png"></asp:ImageButton>
                                                                </td>
                                                            </tr>

                                                        </ItemTemplate>
                                                        <EmptyDataTemplate>
                                                            No data
                                                        </EmptyDataTemplate>
                                                    </asp:ListView>
                                                    <tr>
                                                        <td colspan="9" style="text-align: right;">
                                                            <asp:Button ID="ButtonAddLab" CssClass="btn btn-info" OnClick="ButtonAddLab_Click" CausesValidation="false" runat="server" Text="Add New Row" /></td>
                                                    </tr>
                                                </table>
                                            </div>
                                        </div>
                                    </div>
                                    <asp:Button ID="btnLabSubmit" runat="server" Text="Submit" class="btn btn-info" OnClick="btnLabSubmit_Click" Visible="False" />
                                    &nbsp;&nbsp;&nbsp;
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>

                        <%--Beginning of Modal Class--%>
                        <div class="modal fade" id="popup" tabindex="-1" role="dialog" aria-labelledby="modalLabelLarge" aria-hidden="true" style="right: 0;">
                            <div class="modal-dialog modal-sm">
                                <div class="modal-content">

                                    <div class="modal-header">

                                        <h4 class="modal-title" id="modalLabelLarge">Patient's Laboratory Test Details</h4>
                                        <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                                            <span aria-hidden="true">&times;</span>
                                        </button>
                                    </div>


                                    <div class="modal-body">
                                        <div class="content">
                                            <div class="row">
                                                <div class="col-sm-12">
                                                    <div class="panel panel-default">
                                                        <div class="panel-heading">
                                                            <h4 class="panel-title">Laboratory Test Result</h4>

                                                        </div>
                                                        <div class="panel-body">
                                                            <div class="col-sm-12">

                                                                <div class="panel-body">
                                                                    <div id="Div1" runat="server" class="grid-view table-responsive" style="height: auto; width: 100%;">
                                                                        <asp:HiddenField ID="HiddenField2" runat="server" />
                                                                        <table class="table table-striped table-bordered" style="width: 100%">
                                                                            <tr class="altRow">
                                                                                <td><b>S/N</b> </td>
                                                                                <td><b>Lab Sub-Items</b> </td>
                                                                                <td><b>Lab Center Name</b> </td>
                                                                                <td><b>Reference Values</b> </td>
                                                                                <td><b>Result Value</b> </td>
                                                                                <td><b>Test Result Desc</b> </td>

                                                                            </tr>
                                                                            <asp:ListView ID="gvListView1" runat="server" OnItemDataBound="gvListView1_ItemDataBound">
                                                                                <ItemTemplate>
                                                                                    <tr class='<%# Convert.ToBoolean(Container.DataItemIndex % 4) ? "altRow" : "normalRow" %>'>
                                                                                        <td>
                                                                                            <%#Container.DataItemIndex+1%>
                                                                                            <asp:HiddenField ID="RowId" runat="server" Value='<%# Eval("LabTestRequestDetailId") %>'></asp:HiddenField>
                                                                                        </td>
                                                                                        <td>
                                                                                            <%#Eval("LaboratoryNameSubDetail1")%>
                                                                                        </td>


                                                                                        <td>
                                                                                            <asp:DropDownList ID="ddllabcenter" Height="40px" Width="150px" runat="server">
                                                                                                <asp:ListItem Value="">Select Center</asp:ListItem>
                                                                                                <asp:ListItem>Hospital Lab</asp:ListItem>
                                                                                                <asp:ListItem>Outside Lab</asp:ListItem>
                                                                                            </asp:DropDownList>
                                                                                        </td>

                                                                                        <td>
                                                                                            <div style="width: 200px;">
                                                                                                <table style="text-align: center; width: 100%;">
                                                                                                    <tr>
                                                                                                        <td>
                                                                                                            <label runat="server" id="MaleNR">M: 60 - 80</label>
                                                                                                        </td>
                                                                                                        <td></td>
                                                                                                        <td>
                                                                                                            <label runat="server" id="FemaleNR">F: 70 - 90 </label>
                                                                                                        </td>

                                                                                                    </tr>

                                                                                                    <tr>
                                                                                                        <td style="border-bottom: thin;">
                                                                                                            <label runat="server" id="ChildNR">C: 120 - 130</label></td>
                                                                                                        <td></td>
                                                                                                        <td style="border-bottom: thin;">
                                                                                                            <label runat="server" id="BabyNR">B: 50 - 60</label></td>
                                                                                                    </tr>
                                                                                                </table>


                                                                                            </div>
                                                                                        </td>

                                                                                        <td>
                                                                                            <asp:TextBox ID="txtResultVal" runat="server" Style="width: 100px" class="form-control" AutoComplete="Off"></asp:TextBox>
                                                                                        </td>

                                                                                        <td>
                                                                                            <asp:TextBox ID="txtResult" runat="server" Style="width: 300px" class="form-control" TextMode="MultiLine" AutoComplete="Off"></asp:TextBox>
                                                                                        </td>
                                                                                    </tr>
                                                                                </ItemTemplate>
                                                                                <EmptyDataTemplate>
                                                                                    No data
                                                                                </EmptyDataTemplate>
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
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>


                    <%--  End of Modal Class--%>

                    <%--  Patient Laboratory Test Request Ends Here--%>


                    <%--  Patient Prescription Starts Here--%>
                    <div class="col-sm-12">
                        <div class="card panel-wrap panel panel-default">
                            <div class="col-sm-12">
                                <div class="card-body">
                                    <div id="presV" runat="server" class="panel-heading clickable panel-collapse">
                                        <h4 class="title  pull-left">Patient Prescription</h4>
                                        <span class="pull-right "><i class="glyphicon glyphicon-plus"></i></span>
                                        <div style="clear: both"></div>
                                    </div>
                                    <%--<asp:UpdatePanel ID="UpdatePanel5" runat="server" UpdateMode="Conditional">
                    <ContentTemplate>--%>
                                    <div class="row">
                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>Prescribed By</label>
                                                <asp:DropDownList ID="ddlPrescribeBy" runat="server" class="form-control"></asp:DropDownList>
                                            </div>
                                        </div>
                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>Prescription Date </label>
                                                <asp:TextBox ID="txtPresDate" runat="server" class="form-control" AutoComplete="Off"></asp:TextBox>
                                                <ajaxToolkit:CalendarExtender ID="CalendarExtender4" runat="server"
                                                    Format="yyyy-MM-dd" PopupButtonID="txtPresDate" CssClass="Calendar"
                                                    TargetControlID="txtPresDate">
                                                </ajaxToolkit:CalendarExtender>
                                            </div>
                                        </div>


                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>Status</label>
                                                <asp:DropDownList ID="ddlPrsecriptionStatus" runat="server" class="form-control">
                                                    <asp:ListItem>Prescribed</asp:ListItem>
                                                    <asp:ListItem>Dispensed</asp:ListItem>
                                                    <asp:ListItem>Not Available</asp:ListItem>
                                                    <asp:ListItem>Return</asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                        </div>
                                    </div>

                                    <asp:Button ID="btnPrescriptionReq" Visible="false" runat="server" class="btn btn-info" Text="Continue" />
                                </div>

                                <div class="row" id="PrescriptionDiv" runat="server" visible="true">
                                    <div class="col-sm-12">
                                        <div class="panel-body">
                                            <div id="Div4" runat="server" class="grid-view table-responsive" style="height: auto; width: 100%;">
                                                <asp:HiddenField ID="HiddenField1" runat="server" />
                                                <table id="tblEmpDetailsPrescription" class="table table-striped table-bordered" style="width: 100%">
                                                    <tr class="altRow">
                                                        <td><b>S/N</b> </td>
                                                        <td><b>Drug</b> </td>
                                                        <td><b>Prescriber's Comment</b> </td>
                                                        <td runat="server" visible="false"><b>Action</b> </td>
                                                    </tr>
                                                    <%-- Pull and Bind Existing Precsription Data --%>
                                                    <asp:ListView ID="gvPrescriptionPrev" runat="server" OnItemDataBound="gvPrescription_ItemDataBound" OnItemCommand="lstViewEmployeeDetails_ItemCommand" Visible="false">
                                                        <ItemTemplate>
                                                            <tr class='<%# Convert.ToBoolean(Container.DataItemIndex % 2) ? "altRow" : "normalRow" %>'>
                                                                <td>
                                                                    <%#Container.DataItemIndex+1%>
                                                                </td>
                                                                <td>
                                                                    <asp:HiddenField ID="RowId" runat="server" Value='<%# Eval("PrescriptionId") %>'></asp:HiddenField>
                                                                    <asp:DropDownList ID="ddlDrug" Class="form-control" runat="server"></asp:DropDownList>
                                                                    <asp:HiddenField ID="txtDrugid" runat="server" Value='<%# Eval("DrugId") %>' />
                                                                </td>

                                                                <td>
                                                                    <asp:TextBox ID="dosagetxt" Text='<%# Eval("dosagetxt") %>' runat="server" TextMode="MultiLine" Width="500px" AutoComplete="Off" Class="form-control"></asp:TextBox>
                                                                    <asp:HiddenField ID="Hdddosage" runat="server" Value='<%# Eval("dosagetxt") %>' />
                                                                </td>
                                                                <td runat="server" visible="false">
                                                                    <asp:ImageButton ToolTip="Remove record." OnClientClick="javascript:return confirm('Are you sure to remove record?')" ID="imgBtnDelete" CommandName="Del" runat="server" ImageUrl="../Image/delete1.png"></asp:ImageButton>
                                                                </td>
                                                            </tr>

                                                        </ItemTemplate>

                                                    </asp:ListView>
                                                    <%-- Add New Prescription Record --%>
                                                    <asp:ListView ID="gvPrescription" runat="server">
                                                        <ItemTemplate>
                                                            <tr class='<%# Convert.ToBoolean(Container.DataItemIndex % 2) ? "altRow" : "normalRow" %>'>
                                                                <td>
                                                                    <%# Eval("RowNumberId") %>
                                                                </td>
                                                                <td>
                                                                    <asp:HiddenField ID="RowId" runat="server" Value='<%# Eval("PrescriptionId") %>'></asp:HiddenField>
                                                                    <asp:TextBox ID="txtSearchDrug" Class="form-control" runat="server"></asp:TextBox>
                                                                    <asp:HiddenField ID="txtDrugid" runat="server" />
                                                                </td>

                                                                <td>
                                                                    <asp:TextBox ID="dosagetxt" Text='<%# Eval("dosagetxt") %>' runat="server" TextMode="MultiLine" Width="500px" AutoComplete="Off" Class="form-control"></asp:TextBox>
                                                                    <asp:HiddenField ID="Hdddosage" runat="server" Value='<%# Eval("dosagetxt") %>' />
                                                                </td>
                                                                <td runat="server" visible="false">
                                                                    <asp:ImageButton ToolTip="Remove record." OnClientClick="javascript:return confirm('Are you sure to remove record?')" ID="imgBtnDelete" CommandName="Del" runat="server" ImageUrl="../Image/delete1.png"></asp:ImageButton>
                                                                </td>
                                                            </tr>

                                                        </ItemTemplate>

                                                    </asp:ListView>
                                                    <tr>
                                                        <td colspan="3" style="text-align: right;">
                                                            <asp:Button ID="ButtonAdd" CssClass="btn btn-info" OnClick="ButtonAdd_Click" CausesValidation="false" runat="server" Text="Add New Row" /></td>
                                                    </tr>
                                                </table>
                                            </div>
                                        </div>
                                    </div>
                                </div>

                                <div class="row">
                                    <div class="col-sm-6">
                                        <div class="form-group">
                                            <asp:Label ID="lblprescribed" runat="server" Text="Dispensed By "></asp:Label>
                                            <asp:DropDownList ID="ddldeliveredby" runat="server" class="form-control">
                                            </asp:DropDownList>
                                        </div>
                                    </div>
                                    <div class="col-sm-6">
                                        <div class="form-group">
                                            <asp:Label ID="lblremark" runat="server" Text="Dispenser's Remark "></asp:Label>
                                            <%-- Patient's Prescription Begins --%>
                                            <asp:TextBox ID="txtPharmRemark" runat="server" AutoComplete="off"
                                                TextMode="MultiLine" class="form-control"></asp:TextBox>

                                        </div>
                                    </div>
                                </div>

                                <asp:Button ID="btnSubmitPrescription" runat="server" CausesValidation="true" OnClick="btnSubmitPrescription_Click" class="btn btn-info" Text="Submit" Visible="False" />
                                &nbsp;&nbsp;&nbsp;
                            </div>

                            <%-- </ContentTemplate>
                </asp:UpdatePanel>--%>
                        </div>
                    </div>
                    <%-- End of Prescription Div --%>


                    <%--  Patient Proceedure Starts Here--%>
                    <div class="col-sm-12">
                        <div class="panel-wrap panel panel-default">
                            <div id="DivProceedure" runat="server" class="panel-heading clickable panel-collapse">
                                <h4 class="title  pull-left">Patient Surgical Procedure</h4>
                                <span class="pull-right "><i class="glyphicon glyphicon-plus"></i></span>
                                <div style="clear: both"></div>
                            </div>
                            <asp:UpdatePanel ID="UpdatePanel7" runat="server" UpdateMode="Always">
                                <ContentTemplate>
                                    <div class="panel-body">
                                        <div class="col-sm-12">
                                            <div class="row">
                                                <div class="col-sm-4">
                                                    <div class="form-group">
                                                        <label>Surgeon (Procedure Doctor)</label>
                                                        <asp:DropDownList ID="ddlProceedureDoctor" runat="server" class="form-control"></asp:DropDownList>
                                                    </div>
                                                </div>
                                                <div class="col-sm-4">
                                                    <div class="form-group">
                                                        <label>Procedure Date </label>
                                                        <asp:TextBox ID="txtProceedureDate" TextMode="Date" runat="server" class="form-control"></asp:TextBox>
                                                    </div>
                                                </div>

                                                <div class="col-sm-4">
                                                    <div class="form-group">
                                                        <label>Status</label>
                                                        <asp:DropDownList ID="ddlProceedureStatus" runat="server" class="form-control">
                                                            <asp:ListItem>Scheduled</asp:ListItem>
                                                            <asp:ListItem>In-Progress</asp:ListItem>
                                                            <asp:ListItem>Completed</asp:ListItem>
                                                        </asp:DropDownList>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>


                                        <div class="col-sm-12" id="ProceedureDiv" runat="server" visible="true">
                                            <div class="panel-body">
                                                <div id="DivProceedurex" runat="server" class="grid-view table-responsive" style="height: auto; width: 100%;">
                                                    <table id="tblEmpDetailsProceedure" class="table table-striped table-bordered" style="width: 100%">
                                                        <tr class="altRow">
                                                            <td><b>No.</b> </td>
                                                            <td><b>Procedure Name</b></td>
                                                            <td><b>Amount</b> </td>
                                                            <td><b>Doctor's Procedure Comment</b> </td>
                                                            <td runat="server" visible="false"><b>Action</b> </td>
                                                        </tr>
                                                        <%-- Pull and Bind Existing Precsription Data --%>
                                                        <asp:ListView ID="gvProceedurePrev" runat="server" OnItemDataBound="gvProceedurePrev_ItemDataBound" OnItemCommand="gvProceedurePrev_ItemCommand" Visible="false">
                                                            <ItemTemplate>
                                                                <tr class='<%# Convert.ToBoolean(Container.DataItemIndex % 2) ? "altRow" : "normalRow" %>'>
                                                                    <td>
                                                                        <%#Container.DataItemIndex+1%>
                                                                    </td>
                                                                    <td>
                                                                        <asp:HiddenField ID="RowId" runat="server" Value='<%# Eval("PatientProcedureID") %>'></asp:HiddenField>
                                                                        <asp:DropDownList ID="ddlProcedure" AutoPostBack="true" OnSelectedIndexChanged="ddlProcedure_SelectedIndexChanged" Class="form-control" runat="server"></asp:DropDownList>
                                                                        <asp:HiddenField ID="hfProcedureID" runat="server" Value='<%# Eval("ProcedureID") %>' />
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox ID="ProcedureAmount" Text='<%# Eval("ProcedureAmount") %>' runat="server" AutoComplete="Off" Class="form-control"></asp:TextBox>
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox ID="ProcedureDescription" Text='<%# Eval("ProcedureDescription") %>' runat="server" TextMode="MultiLine" Width="500px" AutoComplete="Off" Class="form-control"></asp:TextBox>
                                                                    </td>
                                                                    <td runat="server" visible="false">
                                                                        <asp:ImageButton ToolTip="Remove record." OnClientClick="javascript:return confirm('Are you sure to remove record?')" ID="imgBtnDelete" CommandName="Del" runat="server" ImageUrl="../Image/delete1.png"></asp:ImageButton>
                                                                    </td>
                                                                </tr>

                                                            </ItemTemplate>

                                                        </asp:ListView>
                                                        <%-- Add New Proceedure Record --%>
                                                        <asp:ListView ID="gvProceedure" runat="server" OnItemDataBound="gvProceedurePrev_ItemDataBound" OnItemCommand="gvProceedurePrev_ItemCommand">
                                                            <ItemTemplate>
                                                                <tr class='<%# Convert.ToBoolean(Container.DataItemIndex % 2) ? "altRow" : "normalRow" %>'>
                                                                    <td>
                                                                        <%# Eval("RowNumberId") %>
                                                                    </td>
                                                                    <td>
                                                                        <asp:HiddenField ID="RowId" runat="server" Value='<%# Eval("PatientProcedureID") %>'></asp:HiddenField>

                                                                        <asp:DropDownList ID="ddlProcedure" AutoPostBack="true" OnSelectedIndexChanged="ddlProcedure_SelectedIndexChanged" Class="form-control" runat="server"></asp:DropDownList>
                                                                        <asp:HiddenField ID="hfProcedureID" runat="server" Value='<%# Eval("ProcedureID") %>' />
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox ID="ProcedureAmount" runat="server" AutoComplete="Off" Class="form-control"></asp:TextBox>
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox ID="ProcedureDescription" Text='<%# Eval("ProcedureDescription") %>' runat="server" TextMode="MultiLine" Width="500px" AutoComplete="Off" Class="form-control"></asp:TextBox>
                                                                    </td>
                                                                    <td runat="server" visible="false">
                                                                        <asp:ImageButton ToolTip="Remove record." OnClientClick="javascript:return confirm('Are you sure to remove record?')" ID="imgBtnDelete" CommandName="Del" runat="server" ImageUrl="../Image/delete1.png"></asp:ImageButton>
                                                                    </td>
                                                                </tr>

                                                            </ItemTemplate>

                                                        </asp:ListView>
                                                        <tr>
                                                            <td colspan="4" style="text-align: right;">
                                                                <asp:Button ID="ButtonProceedureAdd" CssClass="btn btn-info" OnClick="ButtonProceedureAdd_Click" CausesValidation="false" runat="server" Text="Add New Row" /></td>
                                                        </tr>
                                                    </table>
                                                </div>
                                            </div>
                                        </div>
                                        <br />
                                    </div>
                                </ContentTemplate>
                            </asp:UpdatePanel>

                        </div>
                    </div>
                    <%-- End of Proceedure Div --%>

                    <%--  Patient Admission Starts Here--%>
                    <div class="col-sm-12">
                        <div class="panel-wrap panel panel-default">
                            <div id="Div3" runat="server" class="panel-heading clickable panel-collapse">
                                <h4 class="title  pull-left">PATIENT ADMISSION</h4>
                                <span class="pull-right "><i class="glyphicon glyphicon-plus"></i></span>
                                <div style="clear: both"></div>
                            </div>
                            <div class="panel-body">
                                <div class="col-sm-12">
                                    <div class="row">
                                        <div class="col-sm-12">
                                            <div class="form-group">
                                                <label>Doctor's Comment</label>
                                                <asp:TextBox ID="txtDoctorComment" TextMode="MultiLine" Height="150px" runat="server" class="form-control"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-sm-6">
                                            <div class="form-group">
                                                <label>Room Name</label>
                                                <asp:DropDownList ID="ddlRoomName" runat="server" class="form-control"></asp:DropDownList>
                                            </div>
                                        </div>

                                        <div class="col-sm-6">
                                            <div class="form-group">
                                                <label>Date Admitted</label>
                                                <asp:TextBox ID="txtDateAdmittedx" TextMode="Date" runat="server" class="form-control"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>

                        </div>
                    </div>
                    <%-- End of Patient Admission Div --%>

                    <div class="col-sm-12">
                        <div class="panel-body">
                            <div class="col-sm-12">
                                <div class="row" runat="server" visible="false" id="cleardiv">
                                    <div class="col-sm-6">
                                        <div class="form-group">
                                            <label><b style="color: red;">Patient Clearance Status</b></label>
                                            <asp:RadioButtonList ID="ClearchkBox" runat="server" RepeatDirection="Horizontal">
                                                <asp:ListItem Value="Not Cleared">&nbsp;&nbsp;Not Cleared&nbsp;&nbsp;&nbsp;&nbsp;</asp:ListItem>
                                                <asp:ListItem Value="Cleared">&nbsp;&nbsp;Cleared&nbsp;&nbsp;&nbsp;&nbsp;</asp:ListItem>
                                            </asp:RadioButtonList>
                                        </div>
                                    </div>
                                </div>
                                <br />
                                <div class="row" runat="server" visible="true" id="finalbuttonhide">
                                    <div class="col-sm-6">
                                        <div class="clearfix"></div>
                                        <div class="form-group">
                                            <asp:Button ID="btnDocSubmit" Width="80px" runat="server" class="btn btn-info" Text="Submit" OnClick="btnDocSubmit_Click" />
                                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                        </div>

                                    </div>
                                </div>
                            </div>
                        </div>

                    </div>

                    <%-- End of Beginning Row --%>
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
    document.getElementById("app0").classList.add("active");
    document.getElementById("app0").nextElementSibling.style.display = "block";
</script>

<script>
    $(document).on('click', '.panel-heading span.clickable', function (e) {
        var $this = $(this);
        if (!$this.hasClass('panel-collapsed')) {
            $this.parents('.panel-wrap').find('.panel-body').slideUp();
            $this.addClass('panel-collapsed');
            $this.find('i').removeClass('glyphicon-minus').addClass('glyphicon-plus');
            $this.find('.panel-title').html("Read more");
        } else {
            $this.parents('.panel-wrap').find('.panel-body').slideDown();
            $this.removeClass('panel-collapsed');
            $this.find('i').removeClass('glyphicon-plus').addClass('glyphicon-minus');
            $this.find('.panel-title').html("Read Less");
        }
    });
    $(document).on('click', '.panel-wrap div.clickable', function (e) {
        var $this = $(this);
        if (!$this.hasClass('panel-collapsed')) {
            $this.parents('.panel-wrap').find('.panel-body').slideUp();
            $this.addClass('panel-collapsed');
            $this.find('i').removeClass('glyphicon-minus').addClass('glyphicon-plus');
            $this.find('.panel-title').html("Read more");

        } else {
            $this.parents('.panel-wrap').find('.panel-body').slideDown();
            $this.removeClass('panel-collapsed');
            $this.find('i').removeClass('glyphicon-plus').addClass('glyphicon-minus');
            $this.find('.panel-title').html("Read Less");
        }
    });

    $(document).ready(function () {
        $('.panel-heading span.clickable').click();
        $('.panel-wrap div.clickable').click();
    });
</script>



