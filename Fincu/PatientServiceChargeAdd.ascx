<%@ Control Language="C#" AutoEventWireup="true" CodeFile="PatientServiceChargeAdd.ascx.cs" Inherits="includeadm_PatientServiceChargeAdd" %>
<script src="/js/jquery-1.10.0.min.js" type="text/javascript"></script>
<script src="/js/jquery-ui.min.js" type="text/javascript"></script>
<link href="/css/jqueryui.css"
    rel="Stylesheet" type="text/css" />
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

            <p style="color: #FF0000; text-align: center">
                <asp:Label ID="MessageLabel" runat="server" Style="color: #FF0000"></asp:Label>
            </p>
            <div style="width: 50%; margin: auto; text-align: center">
                Search by Patient's Number or Name
  <asp:TextBox ID="txtSearch" class="form-control" runat="server" Width="100%"></asp:TextBox>
                <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server"
                    ValidationExpression="[a-zA-Z0-9 ]*$" ErrorMessage="Only alphabets or numbers required" ForeColor="Red" ControlToValidate="txtSearch"></asp:RegularExpressionValidator>
                <asp:HiddenField ID="hfStaffId" runat="server" />
                <br />


                <asp:Button ID="Button1" runat="server" CausesValidation="false" OnClick="Submit" class="btn btn-primary" Text="Search" />
            </div>
            <br />
            <br />
            <br />
            <br />
            <br />
            <br />

            <p style="color: #FF0000; text-align: center">
                <asp:Label ID="Label1" runat="server" Style="color: #FF0000"></asp:Label>
            </p>

            <div class="container-fluid">
                <div class="row">
                    <div class="col-12">
                        <div class="card">
                            <div class="card-body">
                                <%-- <h4 class="card-title">Add Staff Record</h4>--%>
                                <div class="form-body">
                                    <div class="row">
                                        <div class="col-sm-12">
                                            <div class="panel-body">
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

                                        <div class="col-sm-12">
                                            <div class="panel panel-default">
                                                <div class="panel-heading">
                                                    <h4 class="panel-title">Add Patient's Service Charge</h4>
                                                </div>

                                                <div class="panel-body">
                                                    <div class="col-sm-12">
                                                        <div class="panel-body">
                                                            <div class="row">
                                                                <div class="col-sm-6">
                                                                    <div class="form-group">
                                                                        <label>Patient's Name</label>
                                                                        <asp:DropDownList ID="ddlpn" runat="server" class="form-control"></asp:DropDownList>
                                                                    </div>
                                                                </div>
                                                                <div class="col-sm-6">
                                                                    <div class="form-group">
                                                                        <label>Visitation Description</label>
                                                                        <asp:DropDownList ID="ddlsc" runat="server" class="form-control"></asp:DropDownList>
                                                                    </div>
                                                                </div>
                                                                <div class="col-sm-6">
                                                                    <div class="form-group">
                                                                        <label>Charge Description</label>
                                                                        <asp:DropDownList ID="ddlchargedesc" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlchargedesc_SelectedIndexChanged" class="form-control"></asp:DropDownList>
                                                                    </div>
                                                                </div>
                                                                <div class="col-sm-6" runat="server" id="hideDesc" visible="false">
                                                                    <div class="form-group">
                                                                        <label>Charge Description</label>
                                                                        <asp:TextBox ID="txtothercharge" runat="server" class="form-control" AutoComplete="Off"></asp:TextBox>
                                                                    </div>
                                                                </div>

                                                                <div class="col-sm-6">
                                                                    <div class="form-group">
                                                                        <label>Price</label>
                                                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Required" ControlToValidate="txtp" SetFocusOnError="true" EnableClientScript="true" ForeColor="Red"></asp:RequiredFieldValidator>
                                                                        <asp:TextBox ID="txtp" runat="server" class="form-control" AutoComplete="Off"></asp:TextBox>
                                                                        <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ForeColor="Red" ControlToValidate="txtp" ErrorMessage="Enter numeric characters only" ValidationExpression="[0-9.]*$" SetFocusOnError="true" EnableClientScript="true"></asp:RegularExpressionValidator>
                                                                    </div>
                                                                </div>

                                                                <div class="col-sm-6">
                                                                    <div class="form-group">
                                                                        <label style="color: red; font-weight: bold;" runat="server" id="lblStatus">Payment Status </label>
                                                                        <asp:DropDownList ID="ddlPayStatus" runat="server" class="form-control">
                                                                            <asp:ListItem Value="Billed">Billed</asp:ListItem>
                                                                            <asp:ListItem Value="Paid">Paid</asp:ListItem>
                                                                            <asp:ListItem Value="HMO Cleared">HMO Cleared</asp:ListItem>
                                                                            <asp:ListItem Value="HMO Uncleared">HMO Uncleared</asp:ListItem>
                                                                            <asp:ListItem Value="Not Billable">Not Billable</asp:ListItem>
                                                                        </asp:DropDownList>
                                                                    </div>
                                                                </div>
                                                            </div>

                                                            <div class="row">
                                                                <div class="col-sm-6">
                                                                    <div class="clearfix"></div>
                                                                    <asp:Button ID="SubmitButton" runat="server" CausesValidation="true" OnClick="SubmitButton_Click" class="btn btn-info" Text="Submit" />
                                                                    &nbsp;<asp:Button ID="CancelButton" runat="server"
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
    document.getElementById("app8").classList.add("active");
    document.getElementById("app8").nextElementSibling.style.display = "block";
</script>
