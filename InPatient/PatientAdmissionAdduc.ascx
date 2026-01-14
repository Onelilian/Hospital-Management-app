<%@ Control Language="C#" AutoEventWireup="true" CodeFile="PatientAdmissionAdduc.ascx.cs" Inherits="PatientAdmissionAdduc" %>

<script src="/js/jquery-1.10.0.min.js" type="text/javascript"></script>
<script src="/js/jquery-ui.min.js" type="text/javascript"></script>
<link href="/css/jqueryui.css" rel="Stylesheet" type="text/css" />

<style>
    .req {
        color: #F00 !important;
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
                $("[id$=hfSearchId]").val(i.item.val);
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

    <p style="color: #FF0000; text-align: center">
        <asp:Label ID="Label1" runat="server"></asp:Label>
    </p>
    <div class="container-fluid">
        <div class="row">
            <div class="col-12">
                <div class="card">
                    <div class="card-body">
                        <h4 class="card-title">FILL IN-PATIENT TREATMENT DETAILS</h4>
                        <div class="form-body">
                            <p style="color: #FF0000; text-align: center">
                                <asp:Label ID="MessageLabel" runat="server" Style="color: #FF0000"></asp:Label>
                            </p>
                            <div class="panel-body">
                                <div class="col-sm-12">
                                    <div class="panel-body">
                                        <div class="row">
                                            <div class="col-sm-6">
                                                <div class="form-group">
                                                    <label>Patient Name</label>
                                                    <asp:TextBox ID="txtSearch" placeholder="Search patient's name" Font-Bold="true" class="form-control" runat="server" Width="100%"></asp:TextBox>
                                                    <asp:HiddenField ID="hfSearchId" runat="server" />
                                                </div>
                                            </div>

                                            <div class="col-sm-6">
                                                <div class="form-group">
                                                    <label>Doctor Name</label>
                                                    <asp:DropDownList ID="ddlDoctorName" runat="server" class="form-control" AutoComplete="Off"></asp:DropDownList>
                                                </div>
                                            </div>
                                            <div class="col-sm-6 form-group">
                                                <label>Date of Admission</label>
                                                <asp:TextBox ID="txtDateAdmittedx" runat="server" TextMode="Date" class="form-control" Enabled="true" ReadOnly="false"></asp:TextBox>
                                            </div>

                                            <div class="col-sm-6 form-group">
                                                <label>Room Number</label>
                                                <asp:DropDownList ID="ddlRoomName" runat="server" Enabled="true" class="form-control"></asp:DropDownList>
                                            </div>
                                        </div>

                                        <div class="container-fluid">
                                            <div class="row" runat="server" visible="false" id="hidePrevTreatmentComment">
                                                <div class="col-12">
                                                    <div class="card">
                                                        <div style="text-align: center">
                                                            <asp:Label ID="Label2" ForeColor="Red" runat="server"></asp:Label>
                                                        </div>
                                                        <div class="card-body">
                                                            <h4 class="card-title">PREVIOUS OBSERVATIONS & TREATMENTS - <span runat="server" id="lblPatientName"></span></h4>
                                                            <div class="table-responsive" runat="server" id="grid1">
                                                                <table class="table table-striped table-bordered display" style="width: 100%">
                                                                    <thead>
                                                                        <tr>
                                                                            <td><b>No</b></td>
                                                                            <td><b>Treatment Date</b> </td>
                                                                            <td><b>Ward Round Observation</b> </td>
                                                                            <td><b>Doctor's Treatment Comment</b> </td>
                                                                            <td><b>Action</b> </td>
                                                                        </tr>
                                                                    </thead>
                                                                    <tbody>
                                                                        <asp:ListView ID="lvSameAdmssnPrevTreatmentComment" runat="server" OnItemCommand="lvSameAdmssnPrevTreatmentComment_ItemCommand">
                                                                            <ItemTemplate>
                                                                                <tr>
                                                                                    <td>
                                                                                        <%#Container.DataItemIndex+1%>
                                                                                    </td>
                                                                                    <td style="white-space: nowrap"><b><%#Eval("TreatmentDate")%></b></td>
                                                                                    <td><%#Eval("WardRoundObservation")%></td>
                                                                                    <td><%#Eval("TreatmentDescription")%></td>
                                                                                    <td>
                                                                                        <asp:LinkButton ID="imgBtnEdit" CausesValidation="false" runat="server" CommandArgument='<%#Bind("AdmissionTreatmentId") %>' CommandName="Edt" ToolTip="Edit record."><i class="fa fa-edit" style="color:orange">&nbsp;Edit</i></asp:LinkButton></td>
                                                                                </tr>
                                                                            </ItemTemplate>
                                                                        </asp:ListView>
                                                                    </tbody>
                                                                </table>
                                                            </div>
                                                        </div>
                                                    </div>

                                                    <div class="row">
                                                        <div class="col-sm-12">
                                                            <div class="form-group">
                                                                <label>Ward Round New Observations <span class="req">*</span></label>
                                                                <asp:TextBox ID="txtWardRoundObserv" ReadOnly="true" BackColor="White" runat="server" Height="150px" class="form-control" TextMode="MultiLine"></asp:TextBox>
                                                            </div>
                                                        </div>

                                                        <div class="col-sm-12">
                                                            <div class="form-group">
                                                                <label>Doctor's New Treatment Comment <span class="req">*</span></label>
                                                                <asp:TextBox ID="txtDoctorComment" ReadOnly="true" BackColor="White" runat="server" Height="150px" class="form-control" TextMode="MultiLine"></asp:TextBox>
                                                            </div>
                                                        </div>
                                                    </div>

                                                    <div class="row" runat="server" visible="false">
                                                        <div class="col-sm-6">
                                                            <div class="clearfix"></div>
                                                            <asp:Button ID="SubmitButton" runat="server" CausesValidation="false" class="btn btn-info" Text="Submit" OnClick="SubmitButton_Click" />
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

<%--<script type="text/javascript">
    var list = document.getElementsByTagName("li")
    for (var i = 0; i < list.length; i++) {
        if (list[i].classList.contains('active')) {
            list[i].classList.remove("active");
        }
    }
    document.getElementById("app3").classList.add("active");
    document.getElementById("app3").nextElementSibling.style.display = "block";
</script>--%>