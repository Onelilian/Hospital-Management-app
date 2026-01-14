<%@ Control Language="C#" AutoEventWireup="true" CodeFile="treatmentAdd.ascx.cs" Inherits="includeadm_Treatment" %>

<script src="/js/jquery-1.10.0.min.js" type="text/javascript"></script>
<script src="/js/jquery-ui.min.js" type="text/javascript"></script>
<link href="/css/jqueryui.css"
    rel="Stylesheet" type="text/css" />

<style>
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
<%--<div style="width: 50%; margin: auto; text-align: center">
    <asp:TextBox ID="txtSearch" class="form-control" placeholder="Enter patient's name or number" runat="server" AutoCompleteType="Disabled" Width="100%"></asp:TextBox>
    <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server"
        ValidationExpression="[a-zA-Z0-9 ]*$" ErrorMessage="Only alphabets or numbers required" ForeColor="Red" ControlToValidate="txtSearch"></asp:RegularExpressionValidator>
    <asp:HiddenField ID="hfStaffId" runat="server" />
    <br />
    <asp:Button ID="Button1" runat="server" CausesValidation="false" OnClick="Submit" class="btn btn-success" Text="Search " />
</div>
<br />--%>
<div class="page-wrapper">
    <div class="page-breadcrumb">
        <div class="row">
            <div class="col-7 align-self-center">
                <h4 class="page-title text-truncate text-dark font-weight-medium mb-1">PATIENT TREATMENT ADD</h4>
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
        <div class="row">
            <div class="col-12">
                <div class="card">
                    <div class="card-body">
                <div class="panel-heading">
                    <h4 class="panel-title">ADD PATIENT TREATMENT</h4>
                </div>
                <p style="color: #FF0000; text-align: center">
                    <asp:Label ID="lblMessage" runat="server" Style="color: #FF0000"></asp:Label>
                </p>
                <div class="panel-body">
                    <div class="col-sm-12">
                        <div class="panel-body">
                            <div class="row">
                                <div class="col-sm-4">
                                    <div class="form-group">
                                        <label>Patient Name</label>
                                        <asp:DropDownList ID="ddlPatientName" runat="server" class="form-control"></asp:DropDownList>
                                    </div>
                                </div>

                                <div class="col-sm-4">
                                    <div class="form-group">
                                        <label>Patient Type</label>
                                        <asp:DropDownList ID="ddlPatientType" runat="server" class="form-control" AutoComplete="Off"></asp:DropDownList>
                                    </div>
                                </div>

                                <div class="col-sm-4">
                                    <div class="form-group">
                                        <label>UHID No. </label>
                                        <asp:TextBox ID="txtUHIDNo" runat="server" ReadOnly="true" class="form-control" AutoComplete="Off"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-12">
                                    <div class="panel panel-default">
                                        <div class="panel-heading">
                                            <h4 class="panel-title">Patient Complain</h4>
                                        </div>
                                        <div id="grid1" class="grid-view table-responsive" style="height: auto;" width="100%" runat="server">
                                            <table id="tblEmpDetails" class="table table-striped table-bordered" style="width: 100%">
                                                <tr class="altRow bg-dark text-white">
                                                    <td><b>No</b></td>
                                                    <td><b>PatientComplain</b> </td>
                                                    <td><b>Diagnosis</b> </td>
                                                    <td><b>Treatment Plan</b> </td>
                                                    <td><b>Complain Date</b> </td>

                                                </tr>
                                                <asp:ListView ID="ListViewData" runat="server">
                                                    <ItemTemplate>
                                                        <tr class='<%# Convert.ToBoolean(Container.DataItemIndex % 2) ? "altRow" : "normalRow" %>'>
                                                            <td>
                                                                <%#Container.DataItemIndex+1%>
                                                            </td>

                                                            <td><%#Eval("ComplainsDesc")%></td>
                                                            <td><%#Eval("DiagnosisNote")%></td>
                                                            <td><%#Eval("TreatmentPlan")%></td>
                                                            <td><%#Eval("ComplainDate")%></td>

                                                            <td>
                                                                <%--//==== Here we have used CommandName property to distinguish which button is 
                                                      clicked and we have passed our primary key to CommandArgument property. ====//--%>
                                                    
                                                  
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
                            <div class="row">

                                <div class="col-sm-12">
                                    <div class="form-group">
                                        <label>Treatment Description</label>
                                        <asp:TextBox ID="txtTreatmentDesc" runat="server" class="form-control" TextMode="MultiLine" AutoComplete="Off"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Required" ControlToValidate="txtTreatmentDesc" SetFocusOnError="true" EnableClientScript="true" ForeColor="Red"></asp:RequiredFieldValidator>
                                        <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ForeColor="Red" ControlToValidate="txtTreatmentDesc" ErrorMessage="Allowed special characters are , / () and . " ValidationExpression="[A-Za-z 0-9 ,/.()]*$" SetFocusOnError="true" EnableClientScript="true"></asp:RegularExpressionValidator>
                                    </div>
                                </div>

                                <div class="col-sm-12">
                                    <div class="form-group">
                                        <label>Remark</label>
                                        <asp:TextBox ID="txtRemark" runat="server" class="form-control" TextMode="MultiLine" AutoComplete="Off"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Required" ControlToValidate="txtRemark" SetFocusOnError="true" EnableClientScript="true" ForeColor="Red"></asp:RequiredFieldValidator>
                                        <asp:RegularExpressionValidator ID="RegularExpressionValidator3" runat="server" ForeColor="Red" ControlToValidate="txtRemark" ErrorMessage="Allowed special characters are , and . " ValidationExpression="[A-Za-z ,.]*$" SetFocusOnError="true" EnableClientScript="true"></asp:RegularExpressionValidator>
                                    </div>
                                </div>

                                <div class="col-sm-6">
                                    <div class="form-group">

                                        <label>Treated By</label>
                                        <asp:DropDownList ID="ddlTreatedBy" runat="server" class="form-control"></asp:DropDownList>
                                        <asp:Label ID="idcompid" runat="server" Visible="False"></asp:Label>
                                    </div>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-6">
                                    <div class="clearfix"></div>
                                    <asp:Button ID="SubmitButton" runat="server" CausesValidation="true" class="btn btn-info" Text="Submit" OnClick="SubmitButton_Click" />
                                    &nbsp;<asp:Button ID="CancelButton" runat="server"
                                        OnClientClick="return confirm('Are you sure you want to cancel this record?');" Class="btn btn-dark" Text="Cancel" OnClick="CancelButton_Click" />
                                </div>
                            </div>
                            </div></div>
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
