<%@ Control Language="C#" AutoEventWireup="true" CodeFile="PatientHistoryAdd.ascx.cs" Inherits="includeadm_PatientHistoryAdd" %>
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
                <h4 class="page-title text-truncate text-dark font-weight-medium mb-1">Patient Treament History</h4>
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

    <%--<div style="width: 50%; margin: auto; text-align: center">
                Search by Patient's Number or Name
  <asp:TextBox ID="txtSearch" class="form-control" runat="server" Width="100%"></asp:TextBox>
                <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server"
                    ValidationExpression="[a-zA-Z0-9 ]*$" ErrorMessage="Only alphabets or numbers required" ForeColor="Red" ControlToValidate="txtSearch"></asp:RegularExpressionValidator>
                <asp:HiddenField ID="hfStaffId" runat="server" />
                <br />
                <p style="color: #FF0000; text-align: center">
                    <asp:Label ID="MessageLabel" runat="server" Style="color: #FF0000"></asp:Label>
                </p>

                <asp:Button ID="Button1" runat="server" CausesValidation="false" OnClick="Submit" class="btn btn-primary" Text="Search" />
            </div> <br />--%>

    <div class="container-fluid ">
        <div class="row">
            <div class="col-sm-12">
                <div class="card">
                    <div class="card-body">
                        <div class="row">
                            <p style="color: #FF0000; text-align: center">
                                <asp:Label ID="MessageLabel" runat="server" Style="color: #FF0000"></asp:Label>
                            </p>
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



            <div class="col-sm-12">
                <div class="panel panel-default">

                    <div class="card">
                        <div class="col-sm-12">
                            <div class="card-body">
                                <div class="panel-heading">
                                    <h4 class="card-title">Add Patient History</h4>
                                </div>
                                <div class="row">
                                    <div class="col-sm-6">
                                        <div class="form-group">
                                            <label>Patient Name</label>
                                            <asp:DropDownList ID="ddlName" runat="server" class="form-control"></asp:DropDownList>
                                        </div>
                                    </div>
                                    <div class="col-sm-6">
                                        <div class="form-group">
                                            <label>Known Allergies?</label>
                                            <asp:TextBox ID="txtAllergies" runat="server" class="form-control" AutoComplete="Off"></asp:TextBox>
                                            <asp:RegularExpressionValidator ID="RegularExpressionValidator3" runat="server" ForeColor="Red" ControlToValidate="txtAllergies" ErrorMessage="Allowed special characters are () , . - and / only" ValidationExpression="[A-Za-z 0-9 (),.-/]*$" SetFocusOnError="true" EnableClientScript="true"></asp:RegularExpressionValidator>
                                        </div>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-6">
                                        <div class="form-group">
                                            <label>Any History of High or Low Blood pressure? </label>
                                            <asp:RadioButtonList ID="radiobtnhbp" runat="server"
                                                RepeatDirection="Horizontal">
                                                <asp:ListItem Value="Yes">&nbsp;Yes&nbsp;&nbsp;&nbsp;</asp:ListItem>
                                                <asp:ListItem Value="No">&nbsp;No</asp:ListItem>
                                            </asp:RadioButtonList>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Required" ControlToValidate="radiobtnhbp" SetFocusOnError="true" EnableClientScript="true" ForeColor="Red"></asp:RequiredFieldValidator>
                                        </div>
                                    </div>

                                    <div class="col-sm-6">
                                        <div class="form-group">
                                            <label>Have you had any operation or surgery? </label>
                                            <asp:TextBox ID="RBLOorS" runat="server" class="form-control" AutoComplete="Off" TextMode="MultiLine"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Required" ControlToValidate="RBLOorS" SetFocusOnError="true" EnableClientScript="true" ForeColor="Red"></asp:RequiredFieldValidator>
                                            <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ForeColor="Red" ControlToValidate="RBLOorS"
                                                ErrorMessage="Enter alphanumeric characters only" ValidationExpression="[A-Za-z 0-9 ,.]*$" SetFocusOnError="true" EnableClientScript="true"></asp:RegularExpressionValidator>
                                        </div>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-6">
                                        <div class="form-group">
                                            <label>Do you drink alcohol? </label>
                                            <asp:RadioButtonList ID="radioAlcohol" runat="server"
                                                RepeatDirection="Horizontal">
                                                <asp:ListItem Value="Yes">&nbsp;Yes&nbsp;&nbsp;&nbsp;</asp:ListItem>
                                                <asp:ListItem Value="No">&nbsp;No</asp:ListItem>
                                            </asp:RadioButtonList>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ErrorMessage="Required" ControlToValidate="radioAlcohol" SetFocusOnError="true" EnableClientScript="true" ForeColor="Red"></asp:RequiredFieldValidator>

                                        </div>
                                    </div>
                                    <div class="col-sm-6">
                                        <div class="form-group">
                                            <label>Are you epileptic? </label>
                                            <asp:RadioButtonList ID="radioEpil" runat="server"
                                                RepeatDirection="Horizontal">
                                                <asp:ListItem Value="Yes">&nbsp;Yes&nbsp;&nbsp;&nbsp;</asp:ListItem>
                                                <asp:ListItem Value="No">&nbsp;No</asp:ListItem>
                                            </asp:RadioButtonList>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ErrorMessage="Required" ControlToValidate="radioEpil" SetFocusOnError="true" EnableClientScript="true" ForeColor="Red"></asp:RequiredFieldValidator>
                                        </div>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-6">
                                        <div class="form-group">
                                            <label>Are you Asthmatic? </label>
                                            <asp:RadioButtonList ID="radioAsmathic" runat="server"
                                                RepeatDirection="Horizontal">
                                                <asp:ListItem Value="Yes">&nbsp;Yes&nbsp;&nbsp;&nbsp;</asp:ListItem>
                                                <asp:ListItem Value="No">&nbsp;No</asp:ListItem>
                                            </asp:RadioButtonList>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ErrorMessage="Required" ControlToValidate="radioAsmathic" SetFocusOnError="true" EnableClientScript="true" ForeColor="Red"></asp:RequiredFieldValidator>
                                        </div>
                                    </div>
                                    <div class="col-sm-6">
                                        <div class="form-group">
                                            <label>COPD </label>
                                            <asp:TextBox ID="TxtCOPD" runat="server" class="form-control" AutoComplete="Off"></asp:TextBox>
                                            <asp:RegularExpressionValidator ID="RegularExpressionValidator6" runat="server" ForeColor="Red" ControlToValidate="TxtCOPD"
                                                ErrorMessage="Enter alphanumeric characters only" ValidationExpression="[A-Za-z 0-9]*$" SetFocusOnError="true" EnableClientScript="true"></asp:RegularExpressionValidator>
                                        </div>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-6">
                                        <div class="form-group">
                                            <label>Other known health issues </label>
                                            <asp:TextBox ID="txtHI" runat="server" class="form-control" TextMode="MultiLine" AutoComplete="Off"></asp:TextBox>
                                            <asp:RegularExpressionValidator ID="RegularExpressionValidator4" runat="server" ForeColor="Red" ControlToValidate="txtHI"
                                                ErrorMessage="Enter alphanumeric characters only" ValidationExpression="[A-Za-z 0-9 ,.]*$" SetFocusOnError="true" EnableClientScript="true"></asp:RegularExpressionValidator>
                                        </div>
                                    </div>
                                    <div class="col-sm-6">
                                        <div class="form-group">
                                            <label>Past Hospital Admission(s)</label>
                                            <asp:TextBox ID="TxtAd" runat="server" class="form-control" TextMode="MultiLine" AutoComplete="Off"></asp:TextBox>
                                            <asp:RegularExpressionValidator ID="RegularExpressionValidator5" runat="server" ForeColor="Red" ControlToValidate="TxtAd"
                                                ErrorMessage="Enter alphanumeric characters only" ValidationExpression="[A-Za-z 0-9 ,.]*$" SetFocusOnError="true" EnableClientScript="true"></asp:RegularExpressionValidator>
                                        </div>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-6">
                                        <div class="clearfix"></div>
                                        <asp:Button ID="SubmitButton" runat="server" OnClick="SubmitButton_Click" class="btn btn-info" Text="Submit" />
                                        &nbsp;<asp:Button ID="CancelButton" runat="server"
                                            OnClientClick="return confirm('Are you sure you want to cancel this record?');" Class="btn btn-dark" Text="Cancel" OnClick="CancelButton_Click" />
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
    document.getElementById("app2").classList.add("active");
    document.getElementById("app2").nextElementSibling.style.display = "block";
</script>
