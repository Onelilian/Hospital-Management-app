<%@ Control Language="C#" AutoEventWireup="true" CodeFile="PatientNewPage.ascx.cs" Inherits="includeadm_PatientNewPage" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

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

<script src="/js/jquery-1.10.0.min.js" type="text/javascript"></script>
<script src="/js/jquery-ui.min.js" type="text/javascript"></script>
<link href="/css/jqueryui.css" rel="Stylesheet" type="text/css" />
<script type="text/javascript">
    $(function () {
        $("[id$=txtRelativeName]").autocomplete({
            source: function (request, response) {
                $.ajax({
                    url: '<%=ResolveUrl("~/About.aspx/GetHMOPatient") %>',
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
        </div>
    </div>

    <div class="container-fluid">
        <div class="row">
            <div class="col-12">
                <div class="card">
                    <div class="card-body">
                        <%-- <h4 class="card-title">Add Staff Record</h4>--%>
                        <div class="form-body">
                            <div class="row">
                                <div class="col-sm-12">
                                    <div class="row">
                                        <div class="col-sm-3">
                                            <div class="form-group">
                                                <label>Patient Category</label>
                                                <asp:DropDownList ID="ddlPatCategory" class="form-control" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlPatCategory_SelectedIndexChanged">
                                                    <%--<asp:ListItem Value="-1">Select Patient Category to Begin</asp:ListItem>
                                        <asp:ListItem Value="2">PRIVATE</asp:ListItem>
                                        <asp:ListItem Value="3">TPA/HMO</asp:ListItem>--%>
                                                </asp:DropDownList>
                                            </div>
                                        </div>
                                        <div class="col-sm-3" runat="server" id="hideTPAHMONo" visible="true">
                                            <div class="form-group">
                                                <label>TPA/HMO No.</label>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ErrorMessage="*" ControlToValidate="txtTPAHMONo" SetFocusOnError="true" EnableClientScript="true" ForeColor="Red"></asp:RequiredFieldValidator>
                                                <asp:TextBox ID="txtTPAHMONo" runat="server" class="form-control" AutoComplete="Off"></asp:TextBox>
                                                <%--<asp:RegularExpressionValidator ID="RegularExpressionValidator4" runat="server" ForeColor="Red" ControlToValidate="txtTPAHMONo" ErrorMessage="Numeric characters only" ValidationExpression="[0-9]*$" SetFocusOnError="true" EnableClientScript="true"></asp:RegularExpressionValidator>--%>
                                            </div>
                                        </div>
                                        <div class="col-sm-3" runat="server" id="hideScheme" visible="true">
                                            <div class="form-group">
                                                <label>Scheme Name</label>
                                                <asp:DropDownList ID="ddlScheme" class="form-control" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlScheme_SelectedIndexChanged"></asp:DropDownList>
                                            </div>
                                        </div>

                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            <div class="card">
                <div class="card-body">
                    <div class="panel-heading">
                        <h4 class="panel-title"><b><span runat="server" id="patRegHeader">PRIVATE PATIENT - </span></b><b>INFORMATION REGISTRATION</b></h4>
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
                                            <label>Patient ID</label>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="*" ControlToValidate="txtRefNo" SetFocusOnError="true" EnableClientScript="true" ForeColor="Red"></asp:RequiredFieldValidator>
                                            <asp:TextBox ID="txtRefNo" runat="server" class="form-control" AutoComplete="Off"></asp:TextBox>
                                            <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ForeColor="Red" ControlToValidate="txtRefNo" ErrorMessage="Alphanumeric characters only" ValidationExpression="[A-Za-z 0-9]*$" SetFocusOnError="true" EnableClientScript="true"></asp:RegularExpressionValidator>
                                        </div>
                                    </div>
                                    <div class="col-sm-3">
                                        <div class="form-group">
                                            <label>Mobile Number</label>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="*" ControlToValidate="txtPhoneNo" SetFocusOnError="true" EnableClientScript="true" ForeColor="Red"></asp:RequiredFieldValidator>
                                            <asp:TextBox ID="txtPhoneNo" runat="server" class="form-control" Placeholder="2349033903390" MaxLength="13" AutoComplete="Off"></asp:TextBox>
                                            <asp:RegularExpressionValidator ID="RegularExpressionValidator3" runat="server" ForeColor="Red" ControlToValidate="txtPhoneNo" ErrorMessage="Numeric characters only" ValidationExpression="[0-9]*$" SetFocusOnError="true" EnableClientScript="true"></asp:RegularExpressionValidator>
                                        </div>
                                    </div>

                                    <div class="col-sm-3">
                                        <div class="form-group">
                                            <label>Patient Type</label>
                                            <asp:DropDownList ID="ddlPatientType" class="form-control" runat="server"></asp:DropDownList>
                                        </div>
                                    </div>
                                    <div class="col-sm-3" runat="server">
                                        <div class="form-group">
                                            <label>File Number</label>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ErrorMessage="*" ControlToValidate="txtIDProof" SetFocusOnError="true" EnableClientScript="true" ForeColor="Red"></asp:RequiredFieldValidator>
                                            <asp:TextBox ID="txtIDProof" runat="server" class="form-control" AutoComplete="Off"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>

                                <div class="row">
                                    <div class="col-sm-3">
                                        <div class="form-group">
                                            <label>Unique Hospital ID No.</label>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ErrorMessage="*" ControlToValidate="txtUHIDNo" SetFocusOnError="true" EnableClientScript="true" ForeColor="Red"></asp:RequiredFieldValidator>
                                            <asp:TextBox ID="txtUHIDNo" runat="server" class="form-control" AutoComplete="Off"></asp:TextBox>
                                        </div>
                                    </div>

                                    <div class="col-sm-3">
                                        <div class="form-group">
                                            <label>Gender</label>
                                            <asp:DropDownList ID="ddlGender" class="form-control" runat="server">
                                                <asp:ListItem Value="">Select Gender</asp:ListItem>
                                                <asp:ListItem Value="M">Male</asp:ListItem>
                                                <asp:ListItem Value="F">Female</asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                    </div>
                                    <div class="col-sm-3">
                                        <div class="form-group">
                                            <label>Salutation</label>
                                            <asp:DropDownList ID="ddlSalutation" class="form-control" runat="server">
                                                <asp:ListItem>Mr</asp:ListItem>
                                                <asp:ListItem>Mrs</asp:ListItem>
                                                <asp:ListItem>Alhaji</asp:ListItem>
                                                <asp:ListItem>Alhaja</asp:ListItem>
                                                <asp:ListItem>Bar.</asp:ListItem>
                                                <asp:ListItem>Emgr.</asp:ListItem>
                                                <asp:ListItem>Dr.</asp:ListItem>
                                                <asp:ListItem>Master</asp:ListItem>
                                                <asp:ListItem>Miss</asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                    </div>
                                </div>

                                <div class="row">
                                    <div class="col-sm-3">
                                        <div class="form-group">
                                            <label>First Name</label>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator8" runat="server" ErrorMessage="*" ControlToValidate="txtFirstName" SetFocusOnError="true" EnableClientScript="true" ForeColor="Red"></asp:RequiredFieldValidator>
                                            <asp:TextBox ID="txtFirstName" runat="server" class="form-control" AutoComplete="Off"></asp:TextBox>
                                            <asp:RegularExpressionValidator ID="RegularExpressionValidator8" runat="server" ForeColor="Red" ControlToValidate="txtFirstName" ErrorMessage="Alphabetic characters, '- only" ValidationExpression="[A-Za-z '-]*$" SetFocusOnError="true" EnableClientScript="true"></asp:RegularExpressionValidator>
                                        </div>
                                    </div>
                                    <div class="col-sm-3">
                                        <div class="form-group">
                                            <label>Last Name</label>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator9" runat="server" ErrorMessage="*" ControlToValidate="txtLastName" SetFocusOnError="true" EnableClientScript="true" ForeColor="Red"></asp:RequiredFieldValidator>
                                            <asp:TextBox ID="txtLastName" runat="server" class="form-control" AutoComplete="Off"></asp:TextBox>
                                            <asp:RegularExpressionValidator ID="RegularExpressionValidator9" runat="server" ForeColor="Red" ControlToValidate="txtLastName" ErrorMessage="Alphabetic characters, '- only" ValidationExpression="[A-Za-z '-]*$" SetFocusOnError="true" EnableClientScript="true"></asp:RegularExpressionValidator>
                                        </div>
                                    </div>
                                    <div class="col-sm-3">
                                        <div class="form-group">
                                            <label>Marital Status</label>
                                            <asp:DropDownList ID="ddlMaritalStatus" class="form-control" runat="server">
                                                <asp:ListItem>Single</asp:ListItem>
                                                <asp:ListItem>Married</asp:ListItem>
                                                <asp:ListItem>Divorced</asp:ListItem>
                                                <asp:ListItem>Others</asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                    </div>
                                    <div class="col-sm-3">
                                        <div class="form-group">
                                            <label>Religion</label>
                                            <asp:DropDownList ID="ddlReligion" class="form-control" runat="server">
                                                <asp:ListItem>Christianity</asp:ListItem>
                                                <asp:ListItem>Muslim</asp:ListItem>
                                                <asp:ListItem>Others</asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                    </div>
                                </div>

                                <div class="row">
                                    <div class="col-sm-3">
                                        <div class="form-group">
                                            <label>Date Of Birth</label>
                                            <asp:TextBox ID="txtDOB" runat="server" AutoPostBack="true" OnTextChanged="txtDOB_TextChanged" class="form-control" AutoComplete="Off"></asp:TextBox>
                                            <ajaxToolkit:CalendarExtender ID="CalendarExtender1" runat="server"
                                                Format="yyyy-MM-dd" PopupButtonID="txtDOB" CssClass="Calendar"
                                                TargetControlID="txtDOB">
                                            </ajaxToolkit:CalendarExtender>
                                        </div>
                                    </div>
                                    <div class="col-sm-3">
                                        <div class="form-group">
                                            <label>Years</label>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator10" runat="server" ErrorMessage="*" ControlToValidate="txtYears" SetFocusOnError="true" EnableClientScript="true" ForeColor="Red"></asp:RequiredFieldValidator>
                                            <asp:TextBox ID="txtYears" runat="server" class="form-control" ReadOnly="true" AutoComplete="Off"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-sm-3">
                                        <div class="form-group">
                                            <label>Month(s)</label>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator11" runat="server" ErrorMessage="*" ControlToValidate="txtMonths" SetFocusOnError="true" EnableClientScript="true" ForeColor="Red"></asp:RequiredFieldValidator>
                                            <asp:TextBox ID="txtMonths" runat="server" class="form-control" ReadOnly="true" AutoComplete="Off"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-sm-3">
                                        <div class="form-group">
                                            <label>Day(s)</label>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator12" runat="server" ErrorMessage="*" ControlToValidate="txtDays" SetFocusOnError="true" EnableClientScript="true" ForeColor="Red"></asp:RequiredFieldValidator>
                                            <asp:TextBox ID="txtDays" runat="server" class="form-control" ReadOnly="true" AutoComplete="Off"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>

                                <div class="row">
                                    <div class="col-sm-3">
                                        <div class="form-group">
                                            <label>Nationality</label>
                                            <asp:DropDownList ID="ddlNationality" class="form-control" runat="server">
                                                <asp:ListItem Selected="True">Nigerian</asp:ListItem>
                                                <asp:ListItem>Non-Nigerian</asp:ListItem>
                                                <asp:ListItem>Foreign</asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                    </div>
                                    <div class="col-sm-3">
                                        <div class="form-group">
                                            <label>Address</label>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator13" runat="server" ErrorMessage="*" ControlToValidate="txtAddress" SetFocusOnError="true" EnableClientScript="true" ForeColor="Red"></asp:RequiredFieldValidator>
                                            <asp:TextBox ID="txtAddress" runat="server" class="form-control" AutoComplete="Off"></asp:TextBox>
                                            <asp:RegularExpressionValidator ID="RegularExpressionValidator14" runat="server" ForeColor="Red" ControlToValidate="txtAddress" ErrorMessage="Special Characters: -/&,." ValidationExpression="[A-Za-z 0-9 -/&,.]*$" SetFocusOnError="true" EnableClientScript="true"></asp:RegularExpressionValidator>
                                        </div>
                                    </div>
                                    <div class="col-sm-3">
                                        <div class="form-group">
                                            <label>State of Origin</label>
                                            <asp:DropDownList ID="ddlStateOfOrigin" class="form-control" runat="server">
                                                <asp:ListItem Selected="False" Value="">Select State</asp:ListItem>
                                                <asp:ListItem>Abia</asp:ListItem>
                                                <asp:ListItem>Adamawa</asp:ListItem>
                                                <asp:ListItem>Akwa Ibom</asp:ListItem>
                                                <asp:ListItem>Anambra</asp:ListItem>
                                                <asp:ListItem>Bauchi</asp:ListItem>
                                                <asp:ListItem>Bayelsa</asp:ListItem>
                                                <asp:ListItem>Benue</asp:ListItem>
                                                <asp:ListItem>Borno</asp:ListItem>
                                                <asp:ListItem>Cross River</asp:ListItem>
                                                <asp:ListItem>Delta</asp:ListItem>
                                                <asp:ListItem>Ebonyi</asp:ListItem>
                                                <asp:ListItem>Edo</asp:ListItem>
                                                <asp:ListItem>Ekiti</asp:ListItem>
                                                <asp:ListItem>Enugu</asp:ListItem>
                                                <asp:ListItem>FCT</asp:ListItem>
                                                <asp:ListItem>Foreign</asp:ListItem>
                                                <asp:ListItem>Gombe</asp:ListItem>
                                                <asp:ListItem>Imo</asp:ListItem>
                                                <asp:ListItem>Jigawa</asp:ListItem>
                                                <asp:ListItem>Kaduna</asp:ListItem>
                                                <asp:ListItem>Kano</asp:ListItem>
                                                <asp:ListItem>Katsina</asp:ListItem>
                                                <asp:ListItem>Kebbi</asp:ListItem>
                                                <asp:ListItem>Kogi</asp:ListItem>
                                                <asp:ListItem>Kwara</asp:ListItem>
                                                <asp:ListItem>Lagos</asp:ListItem>
                                                <asp:ListItem>Nasarawa</asp:ListItem>
                                                <asp:ListItem>Niger</asp:ListItem>
                                                <asp:ListItem>Ogun</asp:ListItem>
                                                <asp:ListItem>Ondo</asp:ListItem>
                                                <asp:ListItem>Osun</asp:ListItem>
                                                <asp:ListItem>Oyo</asp:ListItem>
                                                <asp:ListItem>Plateau</asp:ListItem>
                                                <asp:ListItem>Rivers</asp:ListItem>
                                                <asp:ListItem>Sokoto</asp:ListItem>
                                                <asp:ListItem>Taraba</asp:ListItem>
                                                <asp:ListItem>Yobe</asp:ListItem>
                                                <asp:ListItem>Zamfara</asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                    </div>
                                    <div class="col-sm-3">
                                        <div class="form-group">
                                            <label>Email Address</label>
                                            <asp:TextBox ID="txtEmailAddress" runat="server" class="form-control" AutoComplete="Off"></asp:TextBox>
                                            <%-- <asp:RegularExpressionValidator ID="RegularExpressionValidator19" runat="server" ForeColor="Red" ControlToValidate="txtEmailAddress" ErrorMessage="Numeric characters only" ValidationExpression="[0-9]*$" SetFocusOnError="true" EnableClientScript="true"></asp:RegularExpressionValidator>--%>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>

            <div class="card">
                <div class="card-body">
                    <div class="panel-heading">
                        <h4 class="panel-title"><b><span runat="server" id="Span1">Next of Kin Details </span></b></h4>
                    </div>

                    <div class="panel-body">
                        <div class="col-sm-12">
                            <div class="panel-body">
                                <div class="row">
                                    <div class="col-sm-3">
                                        <div class="form-group">
                                            <label>Name</label>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ErrorMessage="*" ControlToValidate="txtNextofKinName" SetFocusOnError="true" EnableClientScript="true" ForeColor="Red"></asp:RequiredFieldValidator>
                                            <asp:TextBox ID="txtNextofKinName" runat="server" class="form-control" AutoComplete="Off"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-sm-3">
                                        <div class="form-group">
                                            <label>Mobile Number</label>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" ErrorMessage="*" ControlToValidate="txtNextofKinPhoneNo" SetFocusOnError="true" EnableClientScript="true" ForeColor="Red"></asp:RequiredFieldValidator>
                                            <asp:TextBox ID="txtNextofKinPhoneNo" runat="server" class="form-control" Placeholder="2349033903390" MaxLength="13" AutoComplete="Off"></asp:TextBox>

                                        </div>
                                    </div>

                                    <div class="col-sm-6">
                                        <div class="form-group">
                                            <label>Contact Address</label>
                                            <asp:TextBox ID="txtNextofKinAddress" runat="server" class="form-control" AutoComplete="Off"></asp:TextBox>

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

    <div class="content">
        <div class="row">
            <div class="col-sm-12">
                <div class="card">
                    <div class="card-body">
                        <div class="panel-heading">
                            <h4 class="panel-title"><b>Other Details</b></h4>
                        </div>
                        <div class="panel-body">
                            <div class="col-sm-12">
                                <div class="panel-body">
                                    <div class="row">
                                        <div class="col-sm-3">
                                            <div class="form-group">
                                                <label>Occupation</label>
                                                <asp:TextBox ID="txtOccupation" runat="server" class="form-control" AutoComplete="Off"></asp:TextBox>
                                                <asp:RegularExpressionValidator ID="RegularExpressionValidator5" runat="server" ForeColor="Red" ControlToValidate="txtOccupation" ErrorMessage="Special characters: -/&" ValidationExpression="[A-Za-z -/&]*$" SetFocusOnError="true" EnableClientScript="true"></asp:RegularExpressionValidator>
                                            </div>
                                        </div>
                                        <div class="col-sm-3">
                                            <div class="form-group">
                                                <label>Blood Group</label>
                                                <asp:DropDownList ID="ddlBloodGroup" runat="server" class="form-control">
                                                    <asp:ListItem Value="">Select Blood Group</asp:ListItem>
                                                    <asp:ListItem>O+</asp:ListItem>
                                                    <asp:ListItem>O-</asp:ListItem>
                                                    <asp:ListItem>A+</asp:ListItem>
                                                    <asp:ListItem>B+</asp:ListItem>
                                                    <asp:ListItem>A-</asp:ListItem>
                                                    <asp:ListItem>B-</asp:ListItem>
                                                    <asp:ListItem>AB+</asp:ListItem>
                                                    <asp:ListItem>AB-</asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                        </div>
                                        <div class="col-sm-3">
                                            <div class="form-group">
                                                <label>Weight</label>

                                                <asp:TextBox ID="txtWeight" runat="server" class="form-control" AutoComplete="Off"></asp:TextBox>
                                                <asp:RegularExpressionValidator ID="RegularExpressionValidator22" runat="server" ForeColor="Red" ControlToValidate="txtWeight" ErrorMessage="Special characters: .'" ValidationExpression="[A-Za-z 0-9.']*$" SetFocusOnError="true" EnableClientScript="true"></asp:RegularExpressionValidator>
                                            </div>
                                        </div>
                                        <div class="col-sm-3">
                                            <div class="form-group">
                                                <label>Height</label>

                                                <asp:TextBox ID="txtHeight" runat="server" class="form-control" AutoComplete="Off"></asp:TextBox>
                                                <asp:RegularExpressionValidator ID="RegularExpressionValidator19" runat="server" ForeColor="Red" ControlToValidate="txtHeight" ErrorMessage="Special characters: .'" ValidationExpression="[A-Za-z 0-9.']*$" SetFocusOnError="true" EnableClientScript="true"></asp:RegularExpressionValidator>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="row">
                                        <div class="col-sm-3">
                                            <div class="form-group">
                                                <label>Allergy</label>
                                                <asp:TextBox ID="txtAllergy" runat="server" class="form-control" AutoComplete="Off"></asp:TextBox>
                                                <asp:RegularExpressionValidator ID="RegularExpressionValidator24" runat="server" ForeColor="Red" ControlToValidate="txtAllergy" ErrorMessage="Special characters: &/-.," ValidationExpression="[A-Za-z 0-9  /&-.,]*$" SetFocusOnError="true" EnableClientScript="true"></asp:RegularExpressionValidator>
                                            </div>
                                        </div>
                                        <div class="col-sm-3">
                                            <div class="form-group">
                                                <label>Food Allergy</label>
                                                <asp:TextBox ID="txtFoodAllergy" runat="server" class="form-control" AutoComplete="Off"></asp:TextBox>
                                                <asp:RegularExpressionValidator ID="RegularExpressionValidator25" runat="server" ForeColor="Red" ControlToValidate="txtFoodAllergy" ErrorMessage="Special characters: &/-.," ValidationExpression="[A-Za-z 0-9 /&-.,]*$" SetFocusOnError="true" EnableClientScript="true"></asp:RegularExpressionValidator>
                                            </div>
                                        </div>
                                        <div class="col-sm-3">
                                            <div class="form-group">
                                                <label>Drug Allergy</label>
                                                <asp:TextBox ID="txtDrugAllergy" runat="server" class="form-control" AutoComplete="Off"></asp:TextBox>
                                                <asp:RegularExpressionValidator ID="RegularExpressionValidator27" runat="server" ForeColor="Red" ControlToValidate="txtDrugAllergy" ErrorMessage="Special characters: &/-.," ValidationExpression="[A-Za-z 0-9 /&-.,]*$" SetFocusOnError="true" EnableClientScript="true"></asp:RegularExpressionValidator>
                                            </div>
                                        </div>

                                        <div class="col-sm-3">
                                            <div class="form-group">
                                                <label>Patient Relationship Type</label>
                                                <asp:DropDownList ID="ddlRelationship" AutoPostBack="true" OnSelectedIndexChanged="ddlRelationship_SelectedIndexChanged" class="form-control" runat="server">
                                                    <asp:ListItem Value="">Select Type</asp:ListItem>
                                                    <asp:ListItem>Family Head</asp:ListItem>
                                                    <asp:ListItem>Wife</asp:ListItem>
                                                    <asp:ListItem>Sibling</asp:ListItem>
                                                    <asp:ListItem>Son</asp:ListItem>
                                                    <asp:ListItem>Daughter</asp:ListItem>
                                                    <asp:ListItem>Uncle</asp:ListItem>
                                                    <asp:ListItem>Aunt</asp:ListItem>
                                                    <asp:ListItem>Others</asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                        </div>
                                    </div>


                                    <div class="row">

                                        <div class="col-sm-3" runat="server" visible="false" id="RelativIdDiv">
                                            <div class="form-group">
                                                <label>Family Head</label>
                                                <asp:TextBox ID="txtRelativeName" runat="server" class="form-control" AutoComplete="Off" AutoPostBack="true" OnTextChanged="txtRelID_TextChanged"></asp:TextBox>
                                                <asp:HiddenField ID="hfStaffId" runat="server" />
                                                <asp:RegularExpressionValidator ID="RegularExpressionValidator15" runat="server" ForeColor="Red" ControlToValidate="txtRelativeName" ErrorMessage="Special characters: " ValidationExpression="[A-Za-z '-]*$" SetFocusOnError="true" EnableClientScript="true"></asp:RegularExpressionValidator>
                                            </div>
                                        </div>


                                        <div class="col-sm-3">
                                            <div class="form-group">
                                                <label>Reference Doctor</label>
                                                <asp:TextBox ID="txtRefDoc" class="form-control" AutoComplete="Off" runat="server"></asp:TextBox>
                                                <asp:RegularExpressionValidator ID="RegularExpressionValidator26" runat="server" ForeColor="Red" ControlToValidate="txtRefDoc" ErrorMessage="Special characters: -'" ValidationExpression="[A-Za-z -']*$" SetFocusOnError="true" EnableClientScript="true"></asp:RegularExpressionValidator>
                                            </div>
                                        </div>
                                        <div class="col-sm-3">
                                            <div class="form-group">
                                                <label>Specialization</label>
                                                <asp:DropDownList ID="ddlSpecialization" class="form-control" runat="server">
                                                    <asp:ListItem>Select Specialization</asp:ListItem>
                                                    <asp:ListItem>Pediatrician</asp:ListItem>
                                                    <asp:ListItem>Endocrinologist</asp:ListItem>
                                                    <asp:ListItem>Neurologist</asp:ListItem>
                                                    <asp:ListItem>Rheumatologist</asp:ListItem>
                                                    <asp:ListItem>Allergist/Immunologist</asp:ListItem>
                                                    <asp:ListItem>Psychiatrist</asp:ListItem>
                                                    <asp:ListItem>Orthopedist</asp:ListItem>
                                                    <asp:ListItem>General Practitioner</asp:ListItem>
                                                    <asp:ListItem>Nephrologist</asp:ListItem>
                                                    <asp:ListItem>Surgeon</asp:ListItem>
                                                    <asp:ListItem>Emergency Physician</asp:ListItem>
                                                    <asp:ListItem>Ophthamologist</asp:ListItem>
                                                    <asp:ListItem>Oncologist</asp:ListItem>
                                                    <asp:ListItem>Urologist</asp:ListItem>
                                                    <asp:ListItem>Otolaryngologist</asp:ListItem>
                                                    <asp:ListItem>Anesthesiologist</asp:ListItem>
                                                    <asp:ListItem>Dermatologist</asp:ListItem>
                                                    <asp:ListItem>Radiologist</asp:ListItem>
                                                    <asp:ListItem>Gastroenterologist</asp:ListItem>
                                                    <asp:ListItem>Cardiologist</asp:ListItem>
                                                    <asp:ListItem>Pulmonologist</asp:ListItem>
                                                    <asp:ListItem>Podiatrist</asp:ListItem>
                                                    <asp:ListItem>OB/GYN</asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                        </div>

                                        <div class="col-sm-3">
                                            <div class="form-group">
                                                <label>Specialist</label>
                                                <asp:DropDownList ID="ddlSpecialist" class="form-control" runat="server">
                                                    <asp:ListItem Value="">Select</asp:ListItem>
                                                    <asp:ListItem>Yes</asp:ListItem>
                                                    <asp:ListItem>No</asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                        </div>


                                        <div class="col-sm-3" id="HideHMO" runat="server" visible="false">
                                            <div class="form-group">
                                                <label>HMO Name</label>
                                                <asp:DropDownList ID="ddlHMO" class="form-control" runat="server">
                                                </asp:DropDownList>
                                            </div>
                                        </div>


                                    </div>

                                    <div class="row" runat="server" visible="false">
                                        <div class="col-sm-3">
                                            <div class="form-group">
                                                <label>Pin Code</label>
                                                <asp:TextBox ID="txtPinCode" runat="server" class="form-control" AutoComplete="Off"></asp:TextBox>
                                                <asp:RegularExpressionValidator ID="RegularExpressionValidator23" runat="server" ForeColor="Red" ControlToValidate="txtPinCode" ErrorMessage="Numeric characters only" ValidationExpression="[0-9]*$" SetFocusOnError="true" EnableClientScript="true"></asp:RegularExpressionValidator>
                                            </div>
                                        </div>
                                        <div class="col-sm-3">
                                            <div class="form-group">
                                                <label>Token No.</label>

                                                <asp:TextBox ID="txtTokenNo" runat="server" class="form-control" AutoComplete="Off"></asp:TextBox>
                                                <asp:RegularExpressionValidator ID="RegularExpressionValidator17" runat="server" ForeColor="Red" ControlToValidate="txtTokenNo" ErrorMessage="Numeric characters only" ValidationExpression="[0-9]*$" SetFocusOnError="true" EnableClientScript="true"></asp:RegularExpressionValidator>
                                            </div>
                                        </div>
                                        <div class="col-sm-3">
                                            <div class="form-group">
                                                <label>Claim ID</label>
                                                <asp:TextBox ID="txtClaimID" runat="server" class="form-control" AutoComplete="Off"></asp:TextBox>
                                                <asp:RegularExpressionValidator ID="RegularExpressionValidator20" runat="server" ForeColor="Red" ControlToValidate="txtClaimID" ErrorMessage="Numeric Characters only" ValidationExpression="[0-9]*$" SetFocusOnError="true" EnableClientScript="true"></asp:RegularExpressionValidator>
                                            </div>
                                        </div>
                                        <div class="col-sm-3" id="HideHMONumber" runat="server" visible="false">
                                            <div class="form-group">
                                                <label>TPA/HMO No.</label>
                                                <asp:TextBox ID="txtEmpIDTPAHMONo" runat="server" class="form-control" AutoComplete="Off"></asp:TextBox>
                                                <asp:RegularExpressionValidator ID="RegularExpressionValidator21" runat="server" ForeColor="Red" ControlToValidate="txtEmpIDTPAHMONo" ErrorMessage="Alphanumeric Characters only" ValidationExpression="[A-Za-z 0-9]*$" SetFocusOnError="true" EnableClientScript="true"></asp:RegularExpressionValidator>
                                            </div>
                                        </div>
                                    </div>



                                    <div class="row">
                                        <div class="col-sm-6">
                                            <div class="clearfix"></div>
                                            <asp:Button ID="SubmitButton" runat="server" OnClick="SubmitButton_Click" class="btn btn-info" Text="Submit" />
                                            &nbsp;<asp:Button ID="CancelButton" runat="server" OnClick="CancelButton_Click"
                                                OnClientClick="return confirm('Are you sure you want to cancel this record?');" Class="btn btn-dark" Text="Cancel" />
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
<script type="text/javascript">

    var list = document.getElementsByTagName("li")
    for (var i = 0; i < list.length; i++) {
        if (list[i].classList.contains('active')) {
            list[i].classList.remove("active");
        }
    }
    document.getElementById("app3").classList.add("active");
    document.getElementById("app3").nextElementSibling.style.display = "block";
</script>
