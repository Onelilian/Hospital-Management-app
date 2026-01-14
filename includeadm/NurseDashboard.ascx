<%@ Control Language="C#" AutoEventWireup="true" CodeFile="NurseDashboard.ascx.cs" Inherits="includeadm_NurseDashboard" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<script src="/js/jquery-1.10.0.min.js" type="text/javascript"></script>
<script src="/js/jquery-ui.min.js" type="text/javascript"></script>
<link href="/css/jqueryui.css" rel="Stylesheet" type="text/css" />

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

    #tblEmpDetail {
        width: 100%;
        border: 2px;
        padding: 4px;
        /*margin: 5px 5px 5px 5px;*/
        border-collapse: collapse;
    }

        #tblEmpDetail td {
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

<script src="/js/bootstrap.3.0.3.min.js"></script>
<link href="/Content/bootstrap3.0.3.min.css" rel="stylesheet" media="screen" />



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





<div class="page-wrapper">
    <div class="page-breadcrumb">
        <div class="row">
            <div class="col-7 align-self-center">
                <h4 class="page-title text-truncate text-dark font-weight-medium mb-1">PATIENT(S) WAITING FOR VITALS OR WARD ALLOCATION</h4>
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
    <div class="container-fluid">
        <div class="row">
            <div class="col-12">
                <div class="content" runat="server" id="WaitingListId" visible="false">
                    <div class="card">
                        <div class="card-body">

                            <div class="panel-heading">
                                <h4 class="panel-title"><b>PATIENT(S) WAITING FOR VITALS OR WARD ALLOCATION</b></h4>
                            </div>
                            <div id="grid3WaitingPat" runat="server" class="grid-view table-responsive">
                                <asp:HiddenField ID="HiddenField4" runat="server" />
                                <table id="tblEmpDetailsx" class="table table-striped table-bordered" style="width: 100%;">
                                    <tr class="altRow bg-dark text-white">
                                        <td><b>No.</b> </td>
                                        <td><b>Name</b> </td>
                                        <td><b>Room </b></td>
                                        <td><b>Patient ID</b> </td>
                                        <td><b>Visit Date</b> </td>
                                        <td><b>Visit Time</b> </td>
                                        <td><b>Status</b> </td>
                                        <td><b>Age</b> </td>
                                        <td style="width: 200px;"><b>Action</b></td>
                                    </tr>
                                    <asp:ListView ID="GridWaitingPat" runat="server" OnItemCommand="GridWaitingPat_ItemCommand">
                                        <ItemTemplate>
                                            <tr class='<%# Convert.ToBoolean(Container.DataItemIndex % 2) ? "altRow" : "normalRow" %>'>
                                                <td>
                                                    <%#Container.DataItemIndex+1%>
                                                </td>
                                                <td style="color: blue; white-space: nowrap;">
                                                    <%#Eval("Name")%>
                                                </td>
                                                <td>
                                                    <%#Eval("RoomNo")%>
                                                </td>

                                                <td>
                                                    <%#Eval("PatientId")%>
                                                </td>
                                                <td style="white-space: nowrap">
                                                    <%#Eval("WaitingDate")%>
                                                </td>
                                                <td style="white-space: nowrap" runat="server">
                                                    <%#Eval("WaitingTime")%>
                                                </td>
                                                <td style="color: red; font-weight: bold">
                                                    <%#Eval("Status")%>
                                                </td>
                                                <td>
                                                    <%#Eval("Age")%>
                                                </td>
                                                <td style="width: 200px;">
                                                    <asp:LinkButton ID="LinkButton1" runat="server" ForeColor="White" Font-Bold="true" CssClass="btn btn-warning"
                                                        CommandArgument='<%# Bind("PatientInWaitID")%>' Text="Add Vitals" CausesValidation="false" CommandName="Edt"></asp:LinkButton>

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


                <div class="row" runat="server" visible="false" id="hidePatientAdmission">
                    <div class="col-sm-12" style="height: auto; width: 100%">
                        <div class="card panel-default">
                            <div class="card-body">
                                <div class="panel-heading">
                                    <h4 class="panel-title"><b>PATIENT(S) CURRENTLY ON ADMISSION</b></h4>
                                </div>
                                <div id="Div2" runat="server" class="grid-view table-responsive" style="height: auto; width: 100%">
                                    <asp:HiddenField ID="HiddenField3" runat="server" />
                                    <table id="tblEmpDetail" class="table table-striped table-bordered" style="width: 100%;">
                                        <tr class="altRow bg-dark text-white">
                                            <td><b>No.</b> </td>
                                            <td><b>Name</b> </td>
                                            <td><b>Ward</b> </td>
                                            <td><b>Room No.</b> </td>
                                            <td><b>Admission Date</b> </td>
                                            <td><b>Status</b> </td>
                                            <td style="width: 200px;"><b>Action</b></td>
                                        </tr>
                                        <asp:ListView ID="grdPatientAdmission" runat="server" OnItemCommand="grdPatientAdmission_ItemCommand">
                                            <ItemTemplate>
                                                <tr class='<%# Convert.ToBoolean(Container.DataItemIndex % 2) ? "altRow" : "normalRow" %>'>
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
            </div>
        </div>

        <%--<div style="width: 100%; margin: auto;">--%>
        <div class="row">
            <div class="col-sm-12">
                <div class="card panel-default">
                    <div class="card-body">
                        <div class="panel-heading">
                            <div class="row">
                                <div class="col-sm-6">
                                    <div class="form-group">
                                        <label>Search Patient by Name or UHID</label>
                                        <asp:TextBox ID="txtSearch" class="form-control" runat="server" Width="100%"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-sm-6">
                                    <div class="form-group">
                                        <label style="color: red;">Click to Select Date of Visitation </label>

                                        <asp:TextBox ID="txtSearchDate" runat="server" class="form-control" ToolTip="yyyy-MM-dd" AutoComplete="Off"></asp:TextBox>
                                        <ajaxToolkit:CalendarExtender ID="CalendarExtender2" runat="server"
                                            Format="yyyy-MM-dd" PopupButtonID="txtSearchDate" CssClass="Calendar"
                                            TargetControlID="txtSearchDate">
                                        </ajaxToolkit:CalendarExtender>
                                    </div>
                                </div>
                            </div>

                            <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server"
                                ValidationExpression="[a-zA-Z0-9 ]*$" SetFocusOnError="true" EnableClientScript="true" ErrorMessage="Only alphabets or numbers required" ForeColor="Red" ControlToValidate="txtSearch"></asp:RegularExpressionValidator>
                            <asp:HiddenField ID="hfStaffId" runat="server" />
                            <br />
                            <asp:Button ID="Button1" runat="server" CausesValidation="false" OnClick="Submit" class="btn btn-primary" Text="Search" />
                        </div>
                    </div>
                </div>
            </div>
        </div>


        <div class="row">
            <div class="col-sm-12">
                <div class="card">
                    <div class="card-body">
                        <div class="row">
                            <div class="col-sm-3">
                                <div class="form-group">
                                    <label>Patient</label>
                                    <asp:TextBox ID="txtname" class="form-control" runat="server" ReadOnly="true"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-sm-2">
                                <div class="form-group">
                                    <label>Category</label>
                                    <asp:DropDownList ID="ddlPatientCat" class="form-control" runat="server" Enabled="false"></asp:DropDownList>
                                </div>
                            </div>
                            <div class="col-sm-2">
                                <div class="form-group">
                                    <label>Date of Birth</label>
                                    <asp:TextBox ID="txtDOB" class="form-control" runat="server" ReadOnly="true"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-sm-1">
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

        <%--</div>
</div>--%>

        <div class="row">
            <div class="col-sm-12" runat="server" id="HideMedicalDetails" visible="false">
                <div class="card panel-default">
                    <div class="card-body">
                        <div class="panel-heading">
                            <h4 class="panel-title">PATIENT'S CURRENT TREATMENT </h4>
                        </div>
                        <div class="col-sm-12">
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
                                <div class="col-sm-12" runat="server" id="LabHisDiv" visible="true">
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
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <div class="row">

            <div class="col-sm-12" runat="server" id="patientPage" visible="true">
                <div class="card">
                    <div class="card-body">
                        <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Always">
                            <ContentTemplate>
                                <div class="panel-wrap panel panel-default">
                                    <div class="panel-heading clickable panel-collapsed">
                                        <div class="title  float-left">Patient Vital Signs</div>
                                        <span class="float-right "><i class="fa fa-caret-down"></i></span>
                                        <div style="clear: both"></div>
                                    </div>
                                    <p style="color: #FF0000; text-align: center">
                                        <asp:Label ID="MessageLabel" runat="server" Style="color: #FF0000"></asp:Label>
                                    </p>

                                    <div class="panel-body">
                                        <div class="col-sm-12">
                                            <div class="panel-body">
                                                <div class="row">
                                                    <div class="col-sm-3">
                                                        <div class="form-group">
                                                            <label>Patient</label>
                                                            <asp:DropDownList ID="ddlPatientId" runat="server" class="form-control" AutoPostBack="True" OnSelectedIndexChanged="ddlPatientId_SelectedIndexChanged">
                                                            </asp:DropDownList>
                                                        </div>
                                                    </div>
                                                    <div class="col-sm-3">
                                                        <div class="form-group">
                                                            <label>Patient Type</label>
                                                            <asp:DropDownList ID="ddlPatientType" runat="server" class="form-control" AutoComplete="Off"></asp:DropDownList>
                                                        </div>
                                                    </div>

                                                    <div class="col-sm-3">
                                                        <div class="form-group">
                                                            <label>UHID No. </label>
                                                            <asp:TextBox ID="txtUHIDNo" runat="server" ReadOnly="true" class="form-control" AutoComplete="Off"></asp:TextBox>
                                                        </div>
                                                    </div>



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

                                                    <div class="col-sm-3" runat="server">
                                                        <div class="form-group">
                                                            <label>Doctor to See</label>
                                                            <asp:DropDownList ID="ddlDoctor" runat="server" class="form-control"></asp:DropDownList>

                                                        </div>
                                                    </div>


                                                    <div class="col-sm-6">
                                                        <div class="form-group">
                                                            <label>Description</label>
                                                            <asp:TextBox ID="txtDescription" runat="server" class="form-control" AutoComplete="Off"></asp:TextBox>

                                                        </div>
                                                    </div>

                                                    <div class="col-sm-3">
                                                        <div class="form-group">
                                                            <label>Visit Date</label>
                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ErrorMessage="Required" ControlToValidate="txtVisitDate" SetFocusOnError="true" EnableClientScript="true" ForeColor="Red" Display="Dynamic"></asp:RequiredFieldValidator>
                                                            <ajaxToolkit:CalendarExtender ID="CalendarExtender1" runat="server"
                                                                Format="yyyy-MM-dd" PopupButtonID="txtVisitDate" CssClass="Calendar"
                                                                TargetControlID="txtVisitDate">
                                                            </ajaxToolkit:CalendarExtender>
                                                            <asp:TextBox ID="txtVisitDate" runat="server" class="form-control" AutoComplete="Off"></asp:TextBox>

                                                        </div>
                                                    </div>
                                                    <div class="col-sm-3">
                                                        <div class="form-group">
                                                            <label>Visit Time</label>
                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Required" ControlToValidate="txtVisitTime" SetFocusOnError="true" EnableClientScript="true" ForeColor="Red" Display="Dynamic"></asp:RequiredFieldValidator>
                                                            <asp:TextBox ID="txtVisitTime" runat="server" class="form-control" ToolTip="E.G 12:02AM" AutoComplete="Off"></asp:TextBox>
                                                        </div>
                                                    </div>

                                                </div>
                                                <div class="row">
                                                    <div class="col-sm-3">
                                                        <div class="form-group">
                                                            <label>Weight(kg)</label><asp:RegularExpressionValidator ID="RegularExpressionValidator4" runat="server" ForeColor="Red" ControlToValidate="txtPatientWeight" ErrorMessage="Allowed Special Characters: . - and /" ValidationExpression="[A-Za-z 0-9. -/]*$" SetFocusOnError="true" EnableClientScript="true" Display="Dynamic"></asp:RegularExpressionValidator>
                                                            <asp:TextBox ID="txtPatientWeight" runat="server" class="form-control" AutoComplete="Off"></asp:TextBox>

                                                        </div>
                                                    </div>
                                                    <div class="col-sm-3">
                                                        <div class="form-group">
                                                            <label>Height(cm)</label>
                                                            <asp:RegularExpressionValidator ID="RegularExpressionValidator6" runat="server" ForeColor="Red" ControlToValidate="txtPatientHeight" ErrorMessage="Allowed Special Characters: . - and /" ValidationExpression="[A-Za-z 0-9. -/]*$" SetFocusOnError="true" EnableClientScript="true" Display="Dynamic"></asp:RegularExpressionValidator>
                                                            <asp:TextBox ID="txtPatientHeight" runat="server" class="form-control" AutoComplete="Off"></asp:TextBox>

                                                        </div>
                                                    </div>

                                                    <div class="col-sm-3">
                                                        <div class="form-group">
                                                            <label>Temperature(°C)</label>
                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ErrorMessage="Required" ControlToValidate="txtPatientTem" SetFocusOnError="true" EnableClientScript="true" ForeColor="Red" Display="Dynamic"></asp:RequiredFieldValidator>
                                                            <asp:TextBox ID="txtPatientTem" runat="server" class="form-control" AutoComplete="Off"></asp:TextBox>
                                                            <asp:RegularExpressionValidator ID="RegularExpressionValidator3" runat="server" ForeColor="Red" ControlToValidate="txtPatientTem" ErrorMessage="Allowed Special Characters: . - and /" ValidationExpression="[A-Za-z 0-9. -/]*$" SetFocusOnError="true" EnableClientScript="true" Display="Dynamic"></asp:RegularExpressionValidator>
                                                        </div>
                                                    </div>
                                                    <div class="col-sm-3">
                                                        <div class="form-group">
                                                            <label>Blood Pressure(mm Hg)</label><asp:RegularExpressionValidator ID="RegularExpressionValidator5" runat="server" ForeColor="Red" ControlToValidate="txtPatientBp" ErrorMessage="Allowed Special Characters: . - and /" ValidationExpression="[A-Za-z 0-9. -/]*$" SetFocusOnError="true" EnableClientScript="true" Display="Dynamic"></asp:RegularExpressionValidator>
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

                                                            <asp:ListView ID="grdPatientRecords" OnItemDataBound="grdPatientRecords_ItemDataBound" OnItemCreated="grdPatientRecords_ItemCreated" runat="server">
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
                                                                            <asp:TextBox runat="server" ID="txtPulseRate1" AutoComplete="off" class="form-control"></asp:TextBox>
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
                                                            <tr>
                                                                <td colspan="5" style="text-align: right;">
                                                                    <button id="ButtonAdd" class="btn btn-info fa fa-plus" onserverclick="ButtonAdd_Click" causesvalidation="false" runat="server">&nbsp;Add more vitals&nbsp;</button>

                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </div>
                                                </div>

                                                <div class="row">
                                                    <div class="col-sm-6">
                                                        <div class="clearfix"></div>
                                                        <asp:Button ID="SubmitButton" runat="server" CausesValidation="false" Text="Submit" class="btn btn-info" OnClick="SubmitButton_Click" />
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                </div>
            </div>
        </div>
        <%--  Patient Vitals Ends Here--%>

        <div class="row">

            <div id="HideAdmissionForm" runat="server" class="col-sm-12" visible="true">
                <div class="card">
                    <div class="card-body">
                        <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Always">
                            <ContentTemplate>
                                <div class="panel-wrap panel panel-default">
                                    <div class="panel-heading clickable panel-collapsed">
                                        <div class="title  float-left">Patient's Admission</div>
                                        <span class="float-right "><i class="fa fa-caret-down"></i></span>
                                        <div style="clear: both"></div>
                                    </div>
                                    <p style="color: #FF0000; text-align: center">
                                        <asp:Label ID="Label2" runat="server" Style="color: #FF0000"></asp:Label>
                                    </p>
                                    <div class="panel-body">
                                        <div class="col-sm-12">
                                            <div class="panel-body">
                                                <div class="row">
                                                    <div class="col-sm-6">
                                                        <div class="form-group">
                                                            <label>Patient Name</label>

                                                            <asp:TextBox ID="txtPatientName" runat="server" class="form-control" AutoComplete="Off"></asp:TextBox>

                                                        </div>
                                                    </div>

                                                    <div class="col-sm-6">
                                                        <div class="form-group">
                                                            <label>Doctor Name</label>

                                                            <asp:DropDownList ID="ddlDoctorName" runat="server" class="form-control" AutoComplete="Off"></asp:DropDownList>

                                                        </div>
                                                    </div>
                                                </div>
                                                <div class="row">
                                                    <div class="col-sm-6">
                                                        <div class="form-group">
                                                            <label>Date Admitted</label>

                                                            <asp:TextBox ID="txtDateAdmitted" runat="server" class="form-control" TextMode="Date"></asp:TextBox>

                                                        </div>
                                                    </div>
                                                    <div class="col-sm-6">
                                                        <div class="form-group">
                                                            <label>Room Number</label>

                                                            <asp:DropDownList ID="ddlRoomNumber" runat="server" class="form-control" AutoComplete="Off"></asp:DropDownList>

                                                        </div>
                                                    </div>
                                                    <div class="col-sm-12">
                                                        <div class="form-group">
                                                            <label>Doctor's Comment</label>

                                                            <asp:TextBox ID="txtDoctorComment" runat="server" class="form-control" TextMode="MultiLine"></asp:TextBox>

                                                        </div>
                                                    </div>
                                                </div>

                                                <div class="row">
                                                    <div class="col-sm-6">
                                                        <div class="clearfix"></div>
                                                        <asp:Button ID="btnAdmission" runat="server" CausesValidation="false" class="btn btn-info" Text="Submit" OnClick="btnAdmission_Click" />
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                </div>
            </div>
        </div>
        <%--  Patient Admission Ends Here--%>

        <div class="row">

            <div id="HideItemCollection" runat="server" class="col-sm-12" visible="true">
                <div class="card">
                    <div class="card-body">
                        <asp:UpdatePanel ID="UpdatePanel3" runat="server" UpdateMode="Always">
                            <ContentTemplate>
                                <div class="panel-wrap panel panel-default">
                                    <div class="panel-heading clickable panel-collapsed">
                                        <div class="title  float-left">Patient's Items Collection</div>
                                        <span class="float-right "><i class="fa fa-caret-down"></i></span>
                                        <div style="clear: both"></div>
                                    </div>
                                    <p style="color: #FF0000; text-align: center">
                                        <asp:Label ID="Label3" runat="server" Style="color: #FF0000"></asp:Label>
                                    </p>
                                    <div class="panel-body">
                                        <div class="col-sm-12">
                                            <div class="panel-body">
                                                <div class="row">
                                                    <div class="col-sm-6">
                                                        <div class="form-group">
                                                            <label>Patient Name</label>
                                                            <asp:TextBox ID="txtPatientAdmittedName" runat="server" class="form-control" AutoComplete="Off"></asp:TextBox>
                                                        </div>
                                                    </div>

                                                    <div class="col-sm-6">
                                                        <div class="form-group">
                                                            <label>Doctor Name</label>
                                                            <asp:TextBox ID="txtDoc" runat="server" class="form-control" AutoComplete="Off"></asp:TextBox>

                                                        </div>
                                                    </div>
                                                </div>
                                                <div class="row">
                                                    <div class="col-sm-6">
                                                        <div class="form-group">
                                                            <label>Date Collected</label>
                                                            <asp:TextBox ID="txtDateCollected" runat="server" class="form-control" TextMode="Date"></asp:TextBox>

                                                        </div>
                                                    </div>

                                                    <div class="col-sm-6">
                                                        <div class="form-group">
                                                            <label>Items Type</label>
                                                            <asp:DropDownList ID="ddlItemType" runat="server" class="form-control">
                                                                <asp:ListItem>Select Type</asp:ListItem>
                                                                <asp:ListItem>Drugs</asp:ListItem>
                                                                <asp:ListItem>Syring</asp:ListItem>
                                                                <asp:ListItem>Blood</asp:ListItem>
                                                                <asp:ListItem>Other Items</asp:ListItem>
                                                            </asp:DropDownList>
                                                        </div>
                                                    </div>
                                                </div>

                                                <div class="row">
                                                    <div class="col-sm-6">
                                                        <div class="form-group">
                                                            <label>Item Name</label>
                                                            <asp:DropDownList ID="ddlItemName" runat="server" class="form-control" TextMode="MultiLine">
                                                            </asp:DropDownList>

                                                        </div>
                                                    </div>

                                                    <div class="col-sm-6">
                                                        <div class="form-group">
                                                            <label>Items Collected</label>
                                                            <asp:TextBox ID="txtItemCollected" runat="server" class="form-control" TextMode="MultiLine"></asp:TextBox>
                                                        </div>
                                                    </div>
                                                </div>

                                                <div class="row">
                                                    <div class="col-sm-6">
                                                        <div class="form-group">
                                                            <label>Item Used</label>
                                                            <asp:TextBox ID="txtItemUsed" runat="server" class="form-control" TextMode="MultiLine">
                                                            </asp:TextBox>
                                                        </div>
                                                    </div>
                                                    <div class="col-sm-6">
                                                        <div class="form-group">
                                                            <label>Nurse Remarks</label>
                                                            <asp:TextBox ID="txtNurRemarks" runat="server" class="form-control" TextMode="MultiLine">
                                                            </asp:TextBox>
                                                        </div>
                                                    </div>

                                                </div>

                                                <div class="row">
                                                    <div class="col-sm-12">
                                                        <div class="form-group">
                                                            <label>Doctor Remarks</label>
                                                            <asp:TextBox ID="txtDoRemarks" runat="server" class="form-control" TextMode="MultiLine">
                                                            </asp:TextBox>

                                                        </div>
                                                    </div>
                                                </div>
                                                <div class="row">
                                                    <div class="col-sm-6">
                                                        <div class="clearfix"></div>
                                                        <asp:Button ID="ItemCollectionButton" runat="server" CausesValidation="false" class="btn btn-info" Text="Submit" OnClick="ItemCollectionButton_Click" />
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                </div>
            </div>
        </div>
        <%--  Patient Items Collection Ends Here--%>

        <div class="row">

            <div id="Div1" runat="server" class="col-sm-12" visible="true">
                <div class="card">
                    <div class="card-body">
                        <asp:UpdatePanel ID="UpdatePanel4" runat="server" UpdateMode="Always">
                            <ContentTemplate>
                                <div class="panel-wrap panel panel-default">
                                    <div class="panel-heading clickable panel-collapsed">
                                        <div class="title  float-left">Patient's Nurse Treatment</div>
                                        <span class="float-right "><i class="fa fa-caret-down"></i></span>
                                        <div style="clear: both"></div>
                                    </div>
                                    <p style="color: #FF0000; text-align: center">
                                        <asp:Label ID="Label4" runat="server" Style="color: #FF0000"></asp:Label>
                                    </p>

                                    <div class="panel-body">
                                        <div class="col-sm-12">
                                            <div class="panel-body">
                                                <div class="row">
                                                    <div class="col-sm-3">
                                                        <div class="form-group">
                                                            <label>Treatment Time</label>
                                                            <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Required" ControlToValidate="txtTreamentTime" SetFocusOnError="true" EnableClientScript="true" ForeColor="Red"></asp:RequiredFieldValidator>--%>
                                                            <asp:TextBox ID="txtTreamentTime" runat="server" class="form-control" TextMode="Time" ToolTip="E.G 12:02 AM"></asp:TextBox>
                                                        </div>
                                                    </div>
                                                    <div class="col-sm-3">
                                                        <div class="form-group">
                                                            <label>Nurse</label>
                                                            <asp:DropDownList ID="ddlNurse" runat="server" class="form-control">
                                                            </asp:DropDownList>
                                                        </div>
                                                    </div>

                                                    <div class="col-sm-12">
                                                        <div class="form-group">
                                                            <label>Treatment Description</label>
                                                            <%-- <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ErrorMessage="Required" ControlToValidate="txtTreatmentGiven" SetFocusOnError="true" EnableClientScript="true" ForeColor="Red"></asp:RequiredFieldValidator>--%>
                                                            <asp:TextBox ID="txtTreatmentGiven" runat="server" class="form-control" TextMode="MultiLine" AutoComplete="Off"></asp:TextBox>
                                                            <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ForeColor="Red" ControlToValidate="txtTreatmentGiven" ErrorMessage="Allowed special characters: , () - / and ." ValidationExpression="[A-Za-z 0-9 ,()-/.]*$" SetFocusOnError="true" EnableClientScript="true"></asp:RegularExpressionValidator>
                                                        </div>
                                                    </div>




                                                    <div class="col-sm-12">
                                                        <div class="form-group">
                                                            <label>Nurse Remark</label>
                                                            <asp:TextBox ID="txtNurseRemark" runat="server" class="form-control" TextMode="MultiLine" AutoComplete="Off"></asp:TextBox>
                                                            <asp:RegularExpressionValidator ID="RegularExpressionValidator7" runat="server" ForeColor="Red" ControlToValidate="txtNurseRemark" ErrorMessage="Allowed special characters: , & and ." ValidationExpression="[A-Za-z 0-9 ,&.]*$" SetFocusOnError="true" EnableClientScript="true"></asp:RegularExpressionValidator>
                                                        </div>
                                                    </div>
                                                </div>
                                                <div class="row">
                                                    <div class="col-sm-6">
                                                        <div class="clearfix"></div>
                                                        <asp:Button ID="btnTreatSubmitButton" runat="server" CausesValidation="true" Text="Submit" class="btn btn-info" OnClick="btnTreatSubmitButton_Click" />

                                                    </div>
                                                </div>
                                            </div>

                                        </div>
                                    </div>

                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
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
    document.getElementById("app2").classList.add("active");
    document.getElementById("app2").nextElementSibling.style.display = "block";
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
