<%@ Control Language="C#" AutoEventWireup="true" CodeFile="PatientVaccinationAdd.ascx.cs" Inherits="includeadm_PatientVaccinationAdd" %>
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

<div class="page-wrapper">
    <div class="page-breadcrumb">
        <div class="row">
            <div class="col-7 align-self-center">
                <h4 class="page-title text-truncate text-dark font-weight-medium mb-1">Patient Immunization</h4>
                <div class="d-flex align-items-center">
                    <nav aria-label="breadcrumb">
                        <ol class="breadcrumb m-0 p-0">
                            <li class="breadcrumb-item"><a href="index.html" class="text-muted">Home</a></li>
                            <li class="breadcrumb-item text-muted active" aria-current="page">Patient Management</li>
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
            <p style="color: #FF0000; text-align: center">
                <asp:Label ID="Label2" runat="server"></asp:Label>
            </p>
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
                                    <label style="color: red;">Click to Select Date of Visitation </label>
                                    <asp:TextBox ID="txtSearchDate" runat="server" TextMode="Date" class="form-control" ToolTip="yyyy-MM-dd" AutoComplete="Off"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-sm-3">
                                <asp:HiddenField ID="hfStaffId" runat="server" />
                                <asp:Button ID="Button1" runat="server" CausesValidation="false" OnClick="Submit" class="btn btn-primary mb-2" Text="Search" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <br />
    <br />

    <div class="container-fluid">
        <div class="row">
            <div class="col-sm-12" runat="server" id="patientPage" visible="false">
                <div class="panel panel-default">
                    <%--<div class="panel-heading">
                                <h4 class="panel-title">Add Patient Vitals For Vaccine Collection</h4>
                            </div>--%>
                    <p style="color: #FF0000; text-align: center">
                        <asp:Label ID="MessageLabel" runat="server" Style="color: #FF0000"></asp:Label>
                    </p>

                    <div class="card">
                        <div class="col-sm-12">
                            <div class="card-body">

                                <div class="row">
                                    <div class="col-sm-6">
                                        <div class="form-group">
                                            <label>Name of Patient</label>
                                            <asp:DropDownList ID="ddlPatientId" runat="server" class="form-control" AutoPostBack="True" OnSelectedIndexChanged="ddlPatientId_SelectedIndexChanged">
                                            </asp:DropDownList>
                                        </div>
                                    </div>
                                    <div class="col-sm-2">
                                        <div class="form-group">
                                            <label>Date of Birth</label>
                                            <asp:TextBox ID="txtDOB" class="form-control" runat="server" ReadOnly="true" BackColor="White"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-sm-2">
                                        <div class="form-group">
                                            <label>Age</label>
                                            <asp:TextBox ID="txtAge" class="form-control" runat="server" ReadOnly="true" BackColor="White"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-sm-2">
                                        <div class="form-group">
                                            <label>Gender</label>
                                            <asp:TextBox ID="txtGender" class="form-control" runat="server" BackColor="White" ReadOnly="true"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-6">
                                        <div class="form-group">
                                            <label>Patient Category</label>
                                            <asp:DropDownList ID="ddlPatientCat" class="form-control" runat="server" Enabled="false"></asp:DropDownList>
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
                                            <asp:TextBox ID="txtVisitDate" TextMode="Date" runat="server" class="form-control"></asp:TextBox>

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
                                    <div class="col-sm-6">
                                        <div class="form-group">
                                            <label>PHC Facilities</label>
                                            <asp:TextBox ID="txtPhcFacilities" class="form-control" runat="server"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-sm-3">
                                        <div class="form-group">
                                            <label>Patient State</label>
                                            <asp:DropDownList ID="ddlState" runat="server" class="form-control" AutoComplete="Off">
                                                <asp:ListItem>Select State</asp:ListItem>
                                                <asp:ListItem>Lagos</asp:ListItem>
                                                <asp:ListItem>Imo</asp:ListItem>
                                                <asp:ListItem>Enugu</asp:ListItem>
                                                <asp:ListItem>Abia</asp:ListItem>
                                                <asp:ListItem>Anambra</asp:ListItem>
                                                <asp:ListItem>Ogun</asp:ListItem>
                                                <asp:ListItem>River</asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                    </div>

                                    <div class="col-sm-3">
                                        <div class="form-group">
                                            <label>Local Government </label>
                                            <asp:DropDownList ID="ddlLGA" runat="server" class="form-control" AutoComplete="Off">
                                                <asp:ListItem>Select Local Government Area</asp:ListItem>
                                                <asp:ListItem>Ikeja</asp:ListItem>
                                                <asp:ListItem>Agege</asp:ListItem>
                                                <asp:ListItem>Oshodi</asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                    </div>


                                </div>
                                <div class="row">
                                    <div class="col-sm-3">
                                        <div class="form-group">
                                            <label>Temperature(°C)</label>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ErrorMessage="Required" ControlToValidate="txtPatientTem" SetFocusOnError="true" EnableClientScript="true" ForeColor="Red" Display="Dynamic"></asp:RequiredFieldValidator>
                                            <asp:TextBox ID="txtPatientTem" runat="server" class="form-control" AutoComplete="Off"></asp:TextBox>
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

                                <div runat="server" id="hideVaccinePanel" visible="true">

                                    <div class="row">
                                        <div class="panel-heading">
                                            <h4 class="card-title bg-primary" style="padding: 10px; color: #FFF; font-weight: bold;">PATIENT'S VACCINATION PANEL</h4>
                                        </div>

                                        <div class="col-sm-12">
                                            <table id="tblListOfPatientVitals" class="table table-striped table-bordered" style="width: 100%">
                                                <tr>

                                                    <td style="white-space: nowrap">
                                                        <b>Vaccine Name</b>
                                                    </td>
                                                    <td style="white-space: nowrap">
                                                        <b>Vaccination Amount</b>
                                                    </td>
                                                    <td style="white-space: nowrap">
                                                        <b>
                                                            <label runat="server" id="lblStatus">Vaccination Payment Status </label>
                                                        </b>
                                                    </td>
                                                    <td style="white-space: nowrap">
                                                        <b>Dose Number</b>
                                                    </td>

                                                </tr>

                                                <asp:ListView ID="grdPatientRecords" OnItemDataBound="grdPatientRecords_ItemDataBound" OnItemCreated="grdPatientRecords_ItemCreated" runat="server">
                                                    <ItemTemplate>
                                                        <tr>
                                                            <td>
                                                                <asp:DropDownList ID="ddlVaccineName" OnSelectedIndexChanged="ddlVaccineName_SelectedIndexChanged" AutoPostBack="true" runat="server" class="form-control"></asp:DropDownList>
                                                                <asp:HiddenField ID="PatientVaccineId" runat="server" Value='<%# Eval("PatientVaccineId")%>' />

                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtVaccinationAmount" placeholder="Vaccination Amount" runat="server" AutoComplete="off" class="form-control" />
                                                            </td>
                                                            <td>
                                                                <asp:DropDownList ID="ddlPayStatus" runat="server" class="form-control">
                                                                    <asp:ListItem Value="Billed">Billed</asp:ListItem>
                                                                    <asp:ListItem Value="Paid">Paid</asp:ListItem>
                                                                    <asp:ListItem Value="HMO Cleared">HMO Cleared</asp:ListItem>
                                                                    <asp:ListItem Value="HMO Uncleared">HMO Uncleared</asp:ListItem>
                                                                    <asp:ListItem Value="Not Billable">Not Billable</asp:ListItem>
                                                                </asp:DropDownList>
                                                            </td>
                                                            <td>
                                                                <asp:DropDownList ID="ddlDoseNumber" runat="server" class="form-control">
                                                                    <asp:ListItem Value="First">1st Dose</asp:ListItem>
                                                                    <asp:ListItem Value="Second">2nd Dose</asp:ListItem>
                                                                    <asp:ListItem Value="Third">3rd Dose</asp:ListItem>
                                                                    <asp:ListItem Value="Fourth">4th Dose</asp:ListItem>
                                                                    <asp:ListItem Value="Fifth">5th Dose</asp:ListItem>
                                                                    <asp:ListItem Value="Sixth">6th Dose</asp:ListItem>
                                                                    <asp:ListItem Value="Seventh">7th Dose</asp:ListItem>
                                                                    <asp:ListItem Value="Eight">8th Dose</asp:ListItem>
                                                                    <asp:ListItem Value="Nineth">9th Dose</asp:ListItem>
                                                                    <asp:ListItem Value="Tenth">10th Dose</asp:ListItem>
                                                                </asp:DropDownList>
                                                            </td>

                                                        </tr>
                                                    </ItemTemplate>
                                                </asp:ListView>
                                                <tr>
                                                    <td colspan="5" style="text-align: right;">
                                                        <button id="ButtonAdd" class="btn btn-info fa fa-plus" onserverclick="ButtonAdd_Click" causesvalidation="false" runat="server">&nbsp;Add more Vaccine&nbsp;</button>

                                                    </td>
                                                </tr>
                                            </table>
                                        </div>

                                    </div>

                                    <div class="row" runat="server" id="hideVaccination" visible="false">
                                        <div class="col-sm-3">
                                            <div class="form-group">
                                                <label>Billing Type</label>
                                                <asp:DropDownList ID="ddlBillingType" runat="server" class="form-control"></asp:DropDownList>

                                            </div>
                                        </div>

                                        <div class="col-sm-3">
                                            <div class="form-group">
                                                <label>Vaccine Time</label>
                                                <asp:TextBox ID="txtVaccineTime" runat="server" class="form-control" AutoComplete="Off"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col-sm-6">
                                            <div class="form-group">
                                                <label>Administered By</label>
                                                <asp:DropDownList ID="ddlAdministeredBy" runat="server" class="form-control">
                                                </asp:DropDownList>
                                            </div>
                                        </div>

                                        <div class="col-sm-12">
                                            <div class="form-group">
                                                <label>Nurse Remark </label>
                                                <asp:TextBox ID="txtNurseRemark" TextMode="MultiLine" runat="server" class="form-control" AutoComplete="Off"></asp:TextBox>

                                            </div>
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

<%--<script src="/assets/libs/jquery/dist/jquery.min.js"></script>--%>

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
