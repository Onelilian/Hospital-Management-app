<%@ Control Language="C#" AutoEventWireup="true" CodeFile="PatientTreamentHistoryuc.ascx.cs" Inherits="includeadm_PatientTreamentHistoryuc" %>
<script src="/js/jquery-1.10.0.min.js" type="text/javascript"></script>
<script src="/js/jquery-ui.min.js" type="text/javascript"></script>
<link href="/css/jqueryui.css" rel="Stylesheet" type="text/css" />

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
<p style="color: #FF0000; text-align: center">
    <asp:Label ID="MessageLabel" runat="server"></asp:Label>
</p>

<br />
<div class="page-wrapper">
    <div class="page-breadcrumb">
        <div class="row">
            <div class="col-7 align-self-center">
                <h4 class="page-title text-truncate text-dark font-weight-medium mb-1">PATIENT'S CURRENT TREATMENT</h4>
                <div class="d-flex align-items-center">
                    <nav aria-label="breadcrumb">
                        <ol class="breadcrumb m-0 p-0">
                            <li class="breadcrumb-item"><a href="index.html" class="text-muted">Home</a></li>
                            <li class="breadcrumb-item text-muted active" aria-current="page">Report</li>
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
                        <div class="row">
                            <div class="col-sm-6">
                                <div class="form-group">
                                    <label>Search Patient by Name or UHID</label>
                                    <asp:TextBox ID="txtSearch" class="form-control" runat="server" Width="100%"></asp:TextBox>
                                    <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server"
                                        ValidationExpression="[a-zA-Z0-9 ]*$" ErrorMessage="Alphanumeric characters allowed" ForeColor="Red" ControlToValidate="txtSearch"></asp:RegularExpressionValidator>
                                    <asp:HiddenField ID="hfStaffId" runat="server" />
                                </div>
                            </div>
                            <div class="col-sm-6">
                                <div class="form-group">
                                    <label style="color: red;">Click to Select Date of Visitations Only</label>

                                    <asp:TextBox ID="txtSearchDate" runat="server" class="form-control" TextMode="Date" ToolTip="yyyy-MM-dd" AutoComplete="Off"></asp:TextBox>

                                </div>
                            </div>
                        </div>
                        <asp:Button ID="Button1" runat="server" CausesValidation="true" OnClick="Submit" class="btn btn-info" Text="Search" />
                    </div>
                </div>
            </div>
        </div>
        <div class="row">
            <div class="col-12">
                <div class="card">
                    <div class="card-body">
                        <div class="col-sm-12">
                            <div class="panel-body">
                                <div class="row">
                                    <div class="col-sm-4">
                                        <div class="form-group">
                                            <label>Name of Patient</label>
                                            <asp:TextBox ID="txtname" class="form-control" runat="server" ReadOnly="true"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-sm-4">
                                        <div class="form-group">
                                            <label>Date of Birth</label>
                                            <asp:TextBox ID="txtAge" class="form-control" runat="server" ReadOnly="true"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-sm-4">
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

                <div runat="server" id="pastmedicalhistoryid" visible="false">
                    <div class="row">
                        <div class="col-12">
                            <div class="card">
                                <div class="card-body">
                                    <h4 class="panel-title">PATIENT PAST MEDICAL HISTORY </h4>
                                </div>
                                <div id="grid1" runat="server" class="grid-view table-responsive" style="height: auto;" width="100" visible="false">
                                    <asp:HiddenField ID="hfContactId" runat="server" />
                                    <table id="tblEmpDetails" class="table table-striped table-bordered" style="width: 100%">
                                        <tr class="altRow  bg-dark text-white">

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
                        </div>
                    </div>
                </div>


                <div runat="server" id="HideMedicalDetails" visible="false">
                    <div class="row">
                        <div class="col-12">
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
                                                        <div class="table table-striped table-bordered">
                                                            <div style="width: 100%; font-size: small">
                                                                <asp:Repeater ID="Repeater1" runat="server">
                                                                    <ItemTemplate>
                                                                        <div runat="server" style="color: white; background-color: #261B2D; padding: 3px; font-size: 16px; font-weight: bolder; width: 100%; text-align: left;">
                                                                            <span><%#Container.ItemIndex+1%>. </span>&nbsp;
                                                <asp:HiddenField ID="hidePatientVisitationId" Value='<%# Eval("PatientVisitRecordId") %>' runat="server" />
                                                                            <asp:LinkButton ID="lblPatientVisitDesc" Font-Underline="false" runat="server" Font-Bold="true" ForeColor="White"
                                                                                CommandArgument='<%# Eval("PatientVisitRecordId") %>' Text='<%#DataBinder.Eval(Container.DataItem,"PatientVisitDesc") %>'
                                                                                Enabled="false"></asp:LinkButton>
                                                                        </div>

                                                                        <div class="col-sm-12" runat="server" id="ComplaintHisDiv" visible="false">
                                                                            <asp:DataList ID="dlComplaintPatientHistory" Width="100%" runat="server" CssClass="grid-view table-responsive" CellSpacing="3" RepeatLayout="Table">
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
                                                                            <asp:DataList ID="dlTreatmentPatientHistory" Width="100%" runat="server" CssClass="grid-view table-responsive" CellSpacing="3" RepeatLayout="Table">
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
                                                                                <tr class="altRow  bg-dark text-white">
                                                                                    <td colspan="6"><b>
                                                                                        <label id="titleLaboratory" runat="server">Patient's Laboratory Test Record(s)</label></b></td>
                                                                                </tr>
                                                                                <tr class="altRow  bg-dark text-white">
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
                                                                                <tr class="altRow  bg-dark text-white">
                                                                                    <td colspan="5"><b>
                                                                                        <label id="titlePrescription" runat="server">Patient's Prescription Record(s)</label></b></td>
                                                                                </tr>
                                                                                <tr class="altRow  bg-dark text-white">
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
<script type="text/javascript">
    var list = document.getElementsByTagName("li")
    for (var i = 0; i < list.length; i++) {
        if (list[i].classList.contains('active')) {
            list[i].classList.remove("active");
        }
    }
    document.getElementById("app13").classList.add("active");
    document.getElementById("app13").nextElementSibling.style.display = "block";
        </script>
