<%@ Control Language="C#" AutoEventWireup="true" CodeFile="PrescriptionAdd.ascx.cs" Inherits="includeadm_PrescriptionAdd" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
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



<script type="text/javascript">
    $(function () {
        $("[id$=ContentPlaceHolder1_PrescriptionAdd_gvPrescription_txtSearchDrug_0]").autocomplete({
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
                $("[id$=ContentPlaceHolder1_PrescriptionAdd_gvPrescription_txtDrugid_0]").val(i.item.val);
            },
            minLength: 1
        });
    });
</script>


<script type="text/javascript">
    $(function () {
        $("[id$=ContentPlaceHolder1_PrescriptionAdd_gvPrescription_txtSearchDrug_1]").autocomplete({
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
                $("[id$=ContentPlaceHolder1_PrescriptionAdd_gvPrescription_txtDrugid_1]").val(i.item.val);
            },
            minLength: 1
        });
    });
</script>

<script type="text/javascript">
    $(function () {
        $("[id$=ContentPlaceHolder1_PrescriptionAdd_gvPrescription_txtSearchDrug_2]").autocomplete({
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
                $("[id$=ContentPlaceHolder1_PrescriptionAdd_gvPrescription_txtDrugid_2]").val(i.item.val);
            },
            minLength: 1
        });
    });
</script>

<script type="text/javascript">
    $(function () {
        $("[id$=ContentPlaceHolder1_PrescriptionAdd_gvPrescription_txtSearchDrug_3]").autocomplete({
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
                $("[id$=ContentPlaceHolder1_PrescriptionAdd_gvPrescription_txtDrugid_3]").val(i.item.val);
            },
            minLength: 1
        });
    });
</script>


<script type="text/javascript">
    $(function () {
        $("[id$=ContentPlaceHolder1_PrescriptionAdd_gvPrescription_txtSearchDrug_4]").autocomplete({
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
                $("[id$=ContentPlaceHolder1_PrescriptionAdd_gvPrescription_txtDrugid_4]").val(i.item.val);
            },
            minLength: 1
        });
    });
</script>

<script type="text/javascript">
    $(function () {
        $("[id$=ContentPlaceHolder1_PrescriptionAdd_gvPrescription_txtSearchDrug_5]").autocomplete({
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
                $("[id$=ContentPlaceHolder1_PrescriptionAdd_gvPrescription_txtDrugid_5]").val(i.item.val);
            },
            minLength: 1
        });
    });
</script>

<script type="text/javascript">
    $(function () {
        $("[id$=ContentPlaceHolder1_PrescriptionAdd_gvPrescription_txtSearchDrug_6]").autocomplete({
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
                $("[id$=ContentPlaceHolder1_PrescriptionAdd_gvPrescription_txtDrugid_6]").val(i.item.val);
            },
            minLength: 1
        });
    });
</script>

<script type="text/javascript">
    $(function () {
        $("[id$=ContentPlaceHolder1_PrescriptionAdd_gvPrescription_txtSearchDrug_7]").autocomplete({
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
                $("[id$=ContentPlaceHolder1_PrescriptionAdd_gvPrescription_txtDrugid_7]").val(i.item.val);
            },
            minLength: 1
        });
    });
</script>

<script type="text/javascript">
    $(function () {
        $("[id$=ContentPlaceHolder1_PrescriptionAdd_gvPrescription_txtSearchDrug_8]").autocomplete({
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
                $("[id$=ContentPlaceHolder1_PrescriptionAdd_gvPrescription_txtDrugid_8]").val(i.item.val);
            },
            minLength: 1
        });
    });
</script>
<div class="page-wrapper">
    <div class="page-breadcrumb">
        <div class="row">
            <div class="col-7 align-self-center">
                <h4 class="page-title text-truncate text-dark font-weight-medium mb-1">Add/Update Prescription Record</h4>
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
<p style="color: #FF0000; text-align: center">
    <asp:Label ID="Label1" runat="server"></asp:Label>
</p>
<div style="width: 45%; margin: auto; text-align: center" id="editpre" runat="server">
    <%--Search by Patient's Number or Name
    <asp:TextBox ID="txtSearch" class="form-control" runat="server" Width="100%"></asp:TextBox>
    <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server"
        ValidationExpression="[a-zA-Z0-9 ]*$" ErrorMessage="Only alphabets or numbers are allowed" ForeColor="Red" ControlToValidate="txtSearch"></asp:RegularExpressionValidator>
    <asp:HiddenField ID="hfStaffId" runat="server" />
    <br />
    <asp:Button ID="Button1" runat="server" CausesValidation="false" OnClick="Submit" class="btn btn-success" Text="Search" />--%>
</div>
<br />

<div class="content" id="presV" runat="server">
<div class="col-sm-12" id="editpre2" runat="server">
         
            <div class="container-fluid">
        <div class="row">
            <div class="col-12">
                <div class="card">
                    <div class="card-body">
                        <div class="row">
                            <div class="col-sm-10">
										<div class="form-body">
											<label>Patient Name</label>
											<asp:TextBox ID="txtSearch" class="form-control" runat="server" Width="100%"></asp:TextBox>
											<asp:HiddenField ID="hfStaffId" runat="server" />
										</div>
									</div>

									<div class="col-sm-2">
										<div class="form-body">
											<label>&nbsp; </label>
											<br />
											<asp:Button ID="Button1" runat="server" CausesValidation="true" OnClick="Submit" class="btn btn-primary" Text="Search" />
										</div>
									</div>

                            <div class="col-sm-3">
                                <div class="form-group">
                                    <label>Date of Birth</label>
                                    <asp:TextBox ID="txtDOB" class="form-control" runat="server" AutoComplete="off" ReadOnly="true"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-sm-3">
                                <div class="form-group">
                                    <label>Age</label>
                                    <asp:TextBox ID="txtAge" class="form-control" runat="server" ReadOnly="true"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-sm-3">
                                <div class="form-group">
                                    <label>Gender</label>
                                    <asp:TextBox ID="txtGender" class="form-control" runat="server" ReadOnly="true"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            </div>
        
        <div class="col-sm-12" runat="server" id="HideMedicalDetails" visible="false">
            
        <div class="row">
            <div class="col-12">
                <div class="card">
                    <div class="card-body">
                <div class="panel-heading">
                    <h4 class="panel-title">PATIENT'S CURRENT DIAGNOSES </h4>
                </div>
                <div class="panel-body">
                    <div class="col-sm-12">
                        <div class="panel-body">
                            <div class="row">
                                <div class="col-sm-12" runat="server" id="ComplaintHisDiv" visible="false">
                                    <asp:DataList ID="dlComplaintPatientHistory" Width="100%" runat="server" CssClass="grid-view table-responsive" RepeatColumns="2" CellSpacing="3" RepeatLayout="Table">
                                        <ItemTemplate>
                                            <table id="tblEmpDetails" class="table table-striped table-bordered" style="width: 100%">
                                                <tr>
                                                    <th colspan="3">
                                                        <b><%# Eval("PatientVisitDesc") %></b>
                                                    </th>
                                                </tr>
                                                <tr>
                                                    <td>Patient Complaint(s) :
                                                    </td>
                                                    <td><%# Eval("Complaints") %>, &nbsp; <%# Eval("ComplainsDescSecond") %> </td>
                                                    <td><%# Eval("DiagnosisNote") %>  </td>
                                                </tr>


                                            </table>
                                        </ItemTemplate>
                                    </asp:DataList>
                                </div>
                                <div class="col-sm-12" runat="server" id="TreatmentHisDiv" visible="false">
                                    <asp:DataList ID="dlTreatmentPatientHistory" Width="100%" runat="server" CssClass="grid-view table-responsive" RepeatColumns="2" CellSpacing="3" RepeatLayout="Table">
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
                                        <tr class="altRow bg-dark text-white">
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
                                        <tr class="altRow bg-dark text-white">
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
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
                </div></div></div>

        <br />
         <div class="row">
            <div class="col-12">
                <div class="card">
                    <div class="card-body">
                <div class="panel-heading">
                    <h4 class="panel-title">Add/Update Prescription Record</h4>
                </div>
                <p style="color: #FF0000; text-align: center">
                    <asp:Label ID="MessageLabel" runat="server" Style="color: #FF0000"></asp:Label>
                </p>

                <div class="panel-body">
                    <div class="col-sm-12">
                        <div class="panel-body">
                            <div class="row">
                                <div class="col-sm-4">
                                    <div class="form-group">
                                        <label>Patient</label>
                                        <asp:DropDownList ID="ddlpatient" runat="server" class="form-control"></asp:DropDownList>
                                    </div>
                                </div>

                                <div class="col-sm-4">
                                    <div class="form-group">
                                        <label>Patient Category</label>
                                        <asp:DropDownList ID="ddlPatientCat" class="form-control" runat="server" Enabled="false"></asp:DropDownList>
                                    </div>
                                </div>

                                <div class="col-sm-4">
                                    <div class="form-group">
                                        <label>Patient Type</label>
                                        <asp:DropDownList ID="ddlPatientType" runat="server" class="form-control" AutoComplete="Off"></asp:DropDownList>
                                    </div>
                                </div>

                                <div class="col-md-4" runat="server" visible="false" id="hideScheme">
                                    <div class="form-group">
                                        <label>Scheme/HMO Name </label>
                                        &nbsp;
                                    <asp:DropDownList ID="ddlSchemeName" runat="server" class="form-control"></asp:DropDownList>

                                    </div>
                                </div>

                                <div class="col-sm-4">
                                    <div class="form-group">
                                        <label>Prescribed By</label>
                                        <asp:DropDownList ID="ddlStaff" runat="server" class="form-control"></asp:DropDownList>
                                    </div>
                                </div>
                                <div class="col-sm-4">
                                    <div class="form-group">
                                        <label>Prescription Date </label>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Required" ControlToValidate="txtPresDate" SetFocusOnError="true" EnableClientScript="true" ForeColor="Red"></asp:RequiredFieldValidator>
                                        <asp:TextBox ID="txtPresDate" runat="server" class="form-control" AutoComplete="Off"></asp:TextBox>
                                        <ajaxToolkit:CalendarExtender ID="CalendarExtender1" runat="server"
                                            Format="yyyy-MM-dd" PopupButtonID="txtPresDate" CssClass="Calendar"
                                            TargetControlID="txtPresDate">
                                        </ajaxToolkit:CalendarExtender>
                                    </div>
                                </div>
                                <div class="col-sm-4">
                                    <div class="form-group">
                                        <asp:Label ID="lblprescribed" runat="server" Text="Delivered By "></asp:Label>
                                        <asp:DropDownList ID="ddldeliveredby" runat="server" class="form-control">
                                        </asp:DropDownList>
                                    </div>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-12">
                                    <div class="form-group">
                                        <label>Patient Diagnosis</label>
                                        <asp:TextBox ID="txtdynogsis" runat="server" ReadOnly="true" BackColor="White" TextMode="MultiLine" AutoComplete="Off" class="form-control"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-sm-12">
                                    <div class="form-group">
                                        <label>Treatment Description</label>
                                        <asp:TextBox ID="txtTreatmentDesc" runat="server" ReadOnly="true" BackColor="White" TextMode="MultiLine" AutoComplete="Off" class="form-control"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-sm-12">
                                    <div class="form-group">
                                        <label>Doctors Remark </label>
                                        <asp:TextBox ID="txtDoctorsRemark" runat="server" TextMode="MultiLine" AutoComplete="Off" class="form-control"></asp:TextBox>

                                    </div>
                                </div>
                                <div class="col-sm-6" runat="server" visible="false" id="NoId">
                                    <div class="form-group">
                                        <label>Number of Items</label>
                                        <asp:DropDownList ID="ddlNumD" runat="server" class="form-control">
                                            <asp:ListItem Value="">Select Number of Items</asp:ListItem>
                                            <asp:ListItem>1</asp:ListItem>
                                            <asp:ListItem>2</asp:ListItem>
                                            <asp:ListItem>3</asp:ListItem>
                                            <asp:ListItem>4</asp:ListItem>
                                            <asp:ListItem>5</asp:ListItem>
                                            <asp:ListItem>6</asp:ListItem>
                                            <asp:ListItem>7</asp:ListItem>
                                            <asp:ListItem>8</asp:ListItem>
                                            <asp:ListItem>9</asp:ListItem>
                                            <asp:ListItem>10</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                </div>
                            </div>


                            <div class="clearfix"></div>
                            <asp:Button ID="ContinueButton" runat="server" class="btn btn-info" Text="Continue" OnClick="ContinueButton_Click" />
                            <asp:Label ID="hideId" runat="server" Visible="False"></asp:Label>
                        </div>
                    </div>
                </div>
            </div>
        </div></div></div>

        <div  id="cloth" runat="server" visible="false">
            <div class="card panel-default">
                <div class="card-body">
                    <div class="col-sm-12">
                        <div class="row">
                            <div class="col-sm-12">
                                <div id="grid1" runat="server" class="grid-view table-responsive" style="height: auto;" width="100%">
                                    <asp:HiddenField ID="hfSelectedRecord" runat="server" />
                                    <table id="tblEmpDetails" class="table table-striped table-bordered" style="width: 100%">
                                        <tr class="altRow">
                                            <td><b>S/N</b> </td>
                                            <td><b>Drug</b> </td>
                                            <td><b>Quantity</b> </td>
                                            <td><b>Dosage</b> </td>
                                            <td><b>Unit Price</b> </td>
                                            <td><b>Total</b> </td>
                                            <td><b>Payment Status</b> </td>
                                        </tr>
                                        <asp:ListView ID="gvPrescription" runat="server" OnItemDataBound="gvPrescription_ItemDataBound">
                                            <ItemTemplate>
                                                <tr class='<%# Convert.ToBoolean(Container.DataItemIndex % 4) ? "altRow" : "normalRow" %>'>
                                                    <td>
                                                        <%#Container.DataItemIndex+1%>
                                                    </td>
                                                    <td>
                                                        <asp:HiddenField ID="RowId" runat="server" Value='<%# Eval("PresDetailId") %>'></asp:HiddenField>
                                                        <asp:DropDownList ID="ddlDrug" OnSelectedIndexChanged="ddlDrug_SelectedIndexChanged" AutoPostBack="true" Class="form-control" runat="server" Visible="false"></asp:DropDownList>
                                                        <asp:TextBox ID="txtSearchDrug" class="form-control" runat="server" Width="300px"></asp:TextBox>
                                                        <asp:HiddenField ID="txtDrugid" runat="server" Value='<%# Eval("DrugIdd") %>' />
                                                    </td>
                                                    <td>
                                                        <asp:TextBox ID="txtQuantity" AutoComplete="Off" Text='<%# Eval("quantity") %>' runat="server" AutoPostBack="true" OnTextChanged="txtQuantity_TextChanged" Class="form-control"></asp:TextBox>
                                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ErrorMessage="*" ControlToValidate="txtQuantity" SetFocusOnError="true" EnableClientScript="true" ForeColor="Red"></asp:RequiredFieldValidator>
                                                    </td>
                                                    <td>
                                                        <asp:TextBox ID="txtDosage" Width="200px" TextMode="MultiLine" Text='<%# Eval("dosagetxt") %>' runat="server" AutoComplete="Off" Class="form-control"></asp:TextBox>
                                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="*" ControlToValidate="txtDosage" SetFocusOnError="true" EnableClientScript="true" ForeColor="Red"></asp:RequiredFieldValidator>
                                                    </td>
                                                    <td>
                                                        <asp:TextBox ID="txtUPrice" Text='<%# Eval("Price") %>' runat="server" AutoComplete="Off" Width="100px" AutoPostBack="true" OnTextChanged="txtUPrice_TextChanged" Class="form-control"></asp:TextBox>
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="lblTotal" Text='<%# Eval("Total") %>' Width="100px" runat="server" Class="form-control"></asp:Label>
                                                    </td>
                                                    <td style="white-space: nowrap;">
                                                        <asp:Label ID="lblPaystatus" Text='<%# Eval("PaymentStatus") %>' runat="server" ForeColor="#ff0000" Font-Bold="true" Class="form-control"></asp:Label>
                                                    </td>
                                                </tr>
                                            </ItemTemplate>
                                        </asp:ListView>
                                        <tr class="altRow">
                                            <td colspan="5"><b>Total Drugs Fee Payable</b> </td>
                                            <td colspan="1"><b>
                                                <asp:Label ID="lblTotalPayable" runat="server" Class="form-control"></asp:Label></b> </td>

                                            <td colspan="1"></td>
                                        </tr>
                                    </table>
                                </div>
                            </div>
                        </div>
                        <br />
                        <div class="row">

                            <div class="col-sm-12">
                                <div class="form-group">
                                    <asp:Label ID="lblremark" runat="server" Text="Pharmacist Remark "></asp:Label>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ErrorMessage="Required" ControlToValidate="txtPharmRemark" SetFocusOnError="true" EnableClientScript="true" ForeColor="Red"></asp:RequiredFieldValidator>
                                    <asp:TextBox ID="txtPharmRemark" runat="server" AutoComplete="off"
                                        TextMode="MultiLine" class="form-control"></asp:TextBox>
                                    <asp:RegularExpressionValidator ID="RegularExpressionValidator3" runat="server" ForeColor="Red" ControlToValidate="txtPharmRemark" ErrorMessage="Allowed special characters are . and , only" ValidationExpression="[A-Za-z 0-9 ,.]*$" SetFocusOnError="true" EnableClientScript="true"></asp:RegularExpressionValidator>
                                </div>
                            </div>


                            <div class="col-sm-6">
                                <div class="form-group">
                                    <label>Status</label>
                                    <asp:DropDownList ID="ddlstatus" runat="server" class="form-control" AutoPostBack="True" OnSelectedIndexChanged="ddlstatus_SelectedIndexChanged">
                                        <asp:ListItem>Prescribed</asp:ListItem>
                                        <asp:ListItem>Dispensed</asp:ListItem>
                                        <asp:ListItem>Not Available</asp:ListItem>
                                        <asp:ListItem>Return</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                            </div>
                        </div>
                    </div>
                    <asp:Button ID="SubmitButton" runat="server" CausesValidation="true" OnClick="SubmitButton_Click" class="btn btn-info" Text="Submit" />
            &nbsp;<asp:Button ID="CancelButton" runat="server"
                OnClientClick="return confirm('Are you sure you want to cancel this record?');" Class="btn btn-warning" Text="Cancel" />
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
    document.getElementById("app9").classList.add("active");
    document.getElementById("app9").nextElementSibling.style.display = "block";
</script>
