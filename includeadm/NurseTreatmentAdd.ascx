<%@ Control Language="C#" AutoEventWireup="true" CodeFile="NurseTreatmentAdd.ascx.cs" Inherits="includeadm_NurseTreatmentAdd" %>

<script src="/js/jquery-1.10.0.min.js" type="text/javascript"></script>
<script src="/js/jquery-ui.min.js" type="text/javascript"></script>
<link href="/css/jqueryui.css" rel="Stylesheet" type="text/css" />

<script src="/js/jquery-1.10.0.min.js" type="text/javascript"></script>
<script src="/js/jquery-ui.min.js" type="text/javascript"></script>
<link href="/css/jqueryui.css" rel="Stylesheet" type="text/css" />

<!-- Bootstrap -->
<script src="/js/bootstrap.3.0.3.min.js"></script>
<link href="/Content/bootstrap3.0.3.min.css" rel="stylesheet" media="screen" />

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
                <h4 class="page-title text-truncate text-dark font-weight-medium mb-1">PATIENT'S CURRENT TREATMENT</h4>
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
    <p style="color: #FF0000; text-align: center">
        <asp:Label ID="Label1" runat="server" Style="color: #FF0000"></asp:Label>
    </p>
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
                                </div>
                            </div>
                            <div class="col-sm-6">
                                <div class="form-group">
                                    <label style="color: red;">Click to Select Date for Past Visitations Only</label>

                                    <asp:TextBox ID="txtSearchDate" runat="server" class="form-control" TextMode="Date" ToolTip="yyyy-MM-dd" AutoComplete="Off"></asp:TextBox>

                                </div>
                            </div>
                        </div>
                        <asp:HiddenField ID="hfStaffId" runat="server" />
                        <br />
                        <asp:Button ID="Button1" runat="server" CausesValidation="false" OnClick="Submit" class="btn btn-primary" Text="Search" />
                    </div>
                    <br />

                </div>
            </div>
        </div>
        <%--<p style="text-align:right">
<asp:LinkButton ID="view" OnClick="view_Click" runat="server" Text="View Patient Visitors List"></asp:LinkButton>
    </p>--%>


        <%-- Patient Treatment History Begins --%>


        <div class="row">
            <div class="col-12">
                <div class="card">
                    <div class="card-body">
                        <div class="row">
                            <div class="col-sm-3">
                                <div class="form-group">
                                    <label>Name of Patient</label>
                                    <asp:TextBox ID="txtname" class="form-control" runat="server" ReadOnly="true"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-sm-3">
                                <div class="form-group">
                                    <label>Patient Category</label>
                                    <asp:DropDownList ID="ddlPatientCat" class="form-control" runat="server"></asp:DropDownList>
                                </div>
                            </div>
                            <div class="col-sm-3">
                                <div class="form-group">
                                    <label>Date of Birth</label>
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


        <div runat="server" id="HideMedicalDetails" visible="false">
            <div class="row">
                <div class="col-12">
                    <div class="card">
                        <div class="card-body">
                            <div class="panel-heading">
                                <h4 class="panel-title">PATIENT'S CURRENT TREATMENT </h4>
                            </div>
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
                                        <tr class="altRow bg-dark text-white">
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
    </div>


    <br />

    <div class="col-sm-12" runat="server" id="AddNurseTreatment" visible="false">
        <div class="row">
            <div class="col-12">
                <div class="card">
                    <div class="card-body">
                        <div class="col-sm-12">
                            <div class="panel-body">
                                <div class="panel-heading">
                                    <h4 class="panel-title">Add Nurse Treatment</h4>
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
                                                        <asp:DropDownList ID="ddlPatientId" runat="server" class="form-control">
                                                        </asp:DropDownList>
                                                    </div>
                                                </div>
                                                <div class="col-sm-4">
                                                    <div class="form-group">
                                                        <label>Patient Type</label>
                                                        <asp:DropDownList ID="ddlPatType" runat="server" class="form-control"></asp:DropDownList>
                                                    </div>
                                                </div>
                                                <div class="col-sm-4">
                                                    <div class="form-group">
                                                        <label>UHID No.</label>
                                                        <asp:TextBox ID="txtUHIDNo" runat="server" ReadOnly="true" class="form-control"></asp:TextBox>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="row">

                                                <div class="col-sm-6">
                                                    <div class="form-group">
                                                        <label>Visitation Description</label>
                                                        <asp:DropDownList ID="ddlsc" runat="server" class="form-control"></asp:DropDownList>
                                                    </div>
                                                </div>

                                                <div class="col-sm-3">
                                                    <div class="form-group">
                                                        <label>Treatment Time</label>
                                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Required" ControlToValidate="txtTreamentTime" SetFocusOnError="true" EnableClientScript="true" ForeColor="Red"></asp:RequiredFieldValidator>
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
                                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Required" ControlToValidate="txtTreatmentGiven" SetFocusOnError="true" EnableClientScript="true" ForeColor="Red"></asp:RequiredFieldValidator>
                                                        <asp:TextBox ID="txtTreatmentGiven" runat="server" class="form-control" TextMode="MultiLine" AutoComplete="Off"></asp:TextBox>
                                                        <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ForeColor="Red" ControlToValidate="txtTreatmentGiven" ErrorMessage="Allowed special characters: , () - / and ." ValidationExpression="[A-Za-z 0-9 ,()-/.]*$" SetFocusOnError="true" EnableClientScript="true"></asp:RegularExpressionValidator>
                                                    </div>
                                                </div>




                                                <div class="col-sm-12">
                                                    <div class="form-group">
                                                        <label>Nurse Remark</label>
                                                        <asp:TextBox ID="txtNurseRemark" runat="server" class="form-control" TextMode="MultiLine" AutoComplete="Off"></asp:TextBox>
                                                        <asp:RegularExpressionValidator ID="RegularExpressionValidator3" runat="server" ForeColor="Red" ControlToValidate="txtNurseRemark" ErrorMessage="Allowed special characters: , & and ." ValidationExpression="[A-Za-z 0-9 ,&.]*$" SetFocusOnError="true" EnableClientScript="true"></asp:RegularExpressionValidator>
                                                    </div>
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
    </div>
</div>
<script type="text/javascript">

    var list = document.getElementsByTagName("li")
    for (var i = 0; i < list.length; i++) {
        if (list[i].classList.contains('active')) {
            list[i].classList.remove("active");
        }
    }
    document.getElementById("app8").classList.add("active");
    document.getElementById("app8").nextElementSibling.style.display = "block";
</script>
