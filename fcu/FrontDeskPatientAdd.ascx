<%@ Control Language="C#" AutoEventWireup="true" CodeFile="FrontDeskPatientAdd.ascx.cs" Inherits="includeadm_FrontDeskPatientAdd" %>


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
    /*
    .altRow {
        background-color: #EFEFEF;
    }*/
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
        <asp:Label ID="Label1" ForeColor="Red" runat="server"></asp:Label>
    </p>
    <%--<div style="width: 45%; margin: auto; text-align: center">
        Search by Patient's Number or Name
    <asp:TextBox ID="txtSearch" class="form-control" runat="server" Width="100%"></asp:TextBox>
        <asp:HiddenField ID="hfStaffId" runat="server" />
        <br />
        <asp:Button ID="Button1" runat="server" CausesValidation="false" OnClick="Submit" class="btn btn-primary" Text="Search" Width="100px" Height="35px" />

        <br />--%>
    <p style="color: #FF0000; text-align: center">
        <asp:Label ID="Label2" runat="server" Style="color: #FF0000"></asp:Label>
    </p>


    <div class="container-fluid">
        <div class="row">
            <div class="col-12" runat="server" id="PatientInfoId" visible="true">
                <div class="card">
                    <div class="card-body">
                        <div class="row">
                            <div class="col-sm-12">
                                <div class="panel-body">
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
                                                <asp:Button ID="Button1" runat="server" CausesValidation="false" OnClick="Submit" class="btn btn-primary" Text="Search" />
                                            </div>
                                        </div>
                                        <div class="col-sm-3">
                                            <div class="form-group">
                                                <label>Patient Category</label>
                                                <asp:DropDownList ID="ddlPatientCat" class="form-control" runat="server"></asp:DropDownList>
                                            </div>
                                        </div>
                                        <div class="col-sm-2">
                                            <div class="form-group">
                                                <label>Date of Birth</label>
                                                <asp:TextBox ID="txtAge" class="form-control" runat="server" ReadOnly="true"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col-sm-2">
                                            <div class="form-group">
                                                <label>Gender</label>
                                                <asp:TextBox ID="txtGender" class="form-control" runat="server" ReadOnly="true"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col-sm-4">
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
                </div>
            </div>

            <div class="col-12" runat="server" id="PatVisitnReasonId" visible="false">
                <div class="card">
                    <div style="text-align: center">
                        <asp:Label ID="MessageLabel" ForeColor="Red" runat="server"></asp:Label>
                    </div>
                    <div class="card-body">
                        <h4 class="card-title">FRONT DESK - &nbsp;Patient&#39;s Consultations</h4>
                        <div class="table-responsive" runat="server" id="grid1">
                            <table id="tblEmpDetails" class="table table-striped table-bordered display" style="width: 100%">
                                <thead>
                                    <tr class="altRow">
                                        <td><b>Bill Date</b></td>
                                        <td><b>Bill Paid by</b></td>
                                        <td><b>Billing Type</b></td>
                                        <td><b>Description</b></td>
                                        <td><b>Amount</b></td>
                                        <td><b>Payment Status</b></td>
                                        <%--<td><b>Validity Period</b></td>--%>
                                    </tr>
                                </thead>
                                <tbody>
                                    <asp:ListView ID="ListViewData" runat="server">
                                        <ItemTemplate>
                                            <tr class="<%#Convert.ToBoolean(Container.DataItemIndex % 2) ? "altRow" : "normalRow" %>">

                                                <td>
                                                    <asp:Label ID="lblBillDate" runat="server" Text='<%#Eval("BillDate") %>'></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="lblName" runat="server" Text='<%#Eval("Name") %>'></asp:Label>
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblBillingType" runat="server" Text='<%#Eval("BillingType") %>'></asp:Label>
                                                    <asp:HiddenField ID="BillingTypeId" Value='<%#Eval("BillingTypeId") %>' runat="server" />
                                                    <asp:HiddenField ID="BillStateDetailsId" Value='<%#Eval("PatientBillStateDetailsId") %>' runat="server" />
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblDescription" runat="server" Text='<%#Eval("Description") %>'></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="lblAmount" runat="server" Text='<%#Eval("Amount") %>'></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="lblStatus" runat="server" Text='<%#Eval("PaymentStatus") %>'></asp:Label></td>
                                                <%--<td><asp:Label ID="Label4" runat="server" Text='<%#Eval("Remaining") %>'></asp:Label></td>--%>
                                        </ItemTemplate>
                                    </asp:ListView>
                                    <asp:ListView ID="ListViewData2" runat="server">
                                        <ItemTemplate>
                                            <tr class="<%#Convert.ToBoolean(Container.DataItemIndex % 2) ? "altRow" : "normalRow" %>">
                                                <td>
                                                    <asp:Label ID="lblBillDate" runat="server" Text='<%#Eval("BillDate") %>'></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="lblName" runat="server" Text='<%#Eval("Name") %>'></asp:Label>
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblBillingType" runat="server" Text='<%#Eval("BillingType") %>'></asp:Label>
                                                    <asp:HiddenField ID="BillingTypeId" Value='<%#Eval("BillingTypeId") %>' runat="server" />
                                                    <asp:HiddenField ID="BillStateDetailsId" Value='<%#Eval("PatientBillStateDetailsId") %>' runat="server" />
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblDescription" runat="server" Text='<%#Eval("Description") %>'></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="lblAmount" runat="server" Text='<%#Eval("Amount") %>'></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="lblStatus" runat="server" Text='<%#Eval("PaymentStatus") %>'></asp:Label></td>
                                                <%--<td><asp:Label ID="Label4" runat="server" Text='<%#Eval("Remaining") %>'></asp:Label></td>--%>
                                        </ItemTemplate>
                                    </asp:ListView>
                                    <asp:ListView ID="ListViewData3" runat="server">
                                        <ItemTemplate>
                                            <tr class="<%#Convert.ToBoolean(Container.DataItemIndex % 2) ? "altRow" : "normalRow" %>">
                                                <td>
                                                    <asp:Label ID="lblBillDate" runat="server" Text='<%#Eval("BillDate") %>'></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="lblName" runat="server" Text='<%#Eval("Name") %>'></asp:Label>
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblBillingType" runat="server" Text='<%#Eval("BillingType") %>'></asp:Label>
                                                    <asp:HiddenField ID="BillingTypeId" Value='<%#Eval("BillingTypeId") %>' runat="server" />
                                                    <asp:HiddenField ID="BillStateDetailsId" Value='<%#Eval("PatientBillStateDetailsId") %>' runat="server" />
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblDescription" runat="server" Text='<%#Eval("Description") %>'></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="lblAmount" runat="server" Text='<%#Eval("Amount") %>'></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="lblStatus" runat="server" Text='<%#Eval("PaymentStatus") %>'></asp:Label></td>
                                                <%--<td><asp:Label ID="Label4" runat="server" Text='<%#Eval("Remaining") %>'></asp:Label></td>--%>
                                        </ItemTemplate>
                                    </asp:ListView>
                                    <asp:ListView ID="ListViewData4" runat="server">
                                        <ItemTemplate>
                                            <tr class="<%#Convert.ToBoolean(Container.DataItemIndex % 2) ? "altRow" : "normalRow" %>">
                                                <td>
                                                    <asp:Label ID="lblBillDate" runat="server" Text='<%#Eval("BillDate") %>'></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="lblName" runat="server" Text='<%#Eval("Name") %>'></asp:Label>
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblBillingType" runat="server" Text='<%#Eval("BillingType") %>'></asp:Label>
                                                    <asp:HiddenField ID="BillingTypeId" Value='<%#Eval("BillingTypeId") %>' runat="server" />
                                                    <asp:HiddenField ID="BillStateDetailsId" Value='<%#Eval("PatientBillStateDetailsId") %>' runat="server" />
                                                </td>
                                                <td>
                                                    <asp:Label ID="lblDescription" runat="server" Text='<%#Eval("Description") %>'></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="lblAmount" runat="server" Text='<%#Eval("Amount") %>'></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="lblStatus" runat="server" Text='<%#Eval("PaymentStatus") %>'></asp:Label></td>
                                                <%--<td><asp:Label ID="Label4" runat="server" Text='<%#Eval("Remaining") %>'></asp:Label></td>--%>
                                        </ItemTemplate>
                                    </asp:ListView>
                                </tbody>

                                <asp:HiddenField ID="hfPatientBillStateDetailsId" runat="server" />
                                <asp:HiddenField ID="hftopPatientBillStateDetailsId" runat="server" />

                            </table>
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-sm-3">
                        </div>
                        <div class="col-sm-3">
                        </div>
                        <div class="col-sm-3">
                        </div>
                        <div class="col-sm-3">
                            <div class="form-group">
                                <asp:LinkButton ID="btnView" runat="server" OnClick="btnView_Click" class="btn btn-primary" Text="View More Records" />
                            </div>
                        </div>
                    </div>
                </div>
                <div class="card">
                    <div class="card-body">
                        <div class="row">
                            <div class="col-sm-3">
                                <div class="form-group">
                                    <label>Patient Type </label>
                                    <asp:DropDownList ID="ddlPatType" runat="server" class="form-control"></asp:DropDownList>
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
                                    <label>Consultation Billing Type</label>
                                    <asp:DropDownList ID="ddlConsulationType" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlVisitationReason_SelectedIndexChanged" class="form-control"></asp:DropDownList>

                                </div>
                            </div>

                            <div class="col-sm-3" runat="server">
                                <div class="form-group">
                                    <label>Consultation Type  </label>
                                    <asp:DropDownList ID="ddlConsultationVisitType" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlConsultationVisitType_SelectedIndexChanged" class="form-control">
                                        <asp:ListItem>Select Consultation Type</asp:ListItem>
                                        <asp:ListItem Value="DAY 1">DAY 1</asp:ListItem>
                                        <asp:ListItem Value="REVIEW">REVIEW</asp:ListItem>
                                        <asp:ListItem Value="SUBSEQUENT REVIEWS">SUBSEQUENT REVIEWS</asp:ListItem>
                                    </asp:DropDownList>

                                </div>
                            </div>

                            <div class="col-sm-3" runat="server" visible="false" id="amountId">
                                <div class="form-group">
                                    <label runat="server" id="lblBillingAmt">Billing Amount </label>
                                    <asp:TextBox ID="txtBiilingAmt" runat="server" Enabled="false" class="form-control"></asp:TextBox>

                                </div>
                            </div>


                            <div class="col-sm-3" runat="server" visible="false" id="feeStatus">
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

                            <div class="col-sm-6" runat="server" id="hideFrontDeskRemark">
                                <div class="form-group">
                                    <label>Front Desk Remark </label>
                                    <asp:TextBox ID="txtFrontdeskRemark" runat="server" class="form-control" AutoComplete="Off"></asp:TextBox>

                                </div>
                            </div>

                            <div class="col-sm-3" runat="server" id="HideLastVisit" visible="false">
                                <div class="form-group">
                                    <label>Date Last Visited </label>
                                    <asp:TextBox ID="txtLastVisit" runat="server" class="form-control" AutoComplete="Off"></asp:TextBox>
                                    <asp:HiddenField ID="hfPrevpatientId" runat="server" />

                                </div>
                            </div>
                            <div class="col-sm-3" runat="server" id="HidePreviousPyament" visible="false">
                                <div class="form-group">
                                    <label>Previous Payment </label>
                                    <asp:TextBox ID="txtPreviousPyament" runat="server" class="form-control" AutoComplete="Off"></asp:TextBox>
                                    <asp:HiddenField ID="hfBillingId" runat="server" />

                                </div>
                            </div>

                            <div class="col-sm-6" runat="server" id="HideRemainingDays" visible="false">
                                <div class="form-group">
                                    <label>Payment Validity</label>
                                    <asp:TextBox ID="txtRemainingDays" runat="server" class="form-control" AutoComplete="Off"></asp:TextBox>

                                </div>
                            </div>
                        </div>

                        <br />
                        <div class="row" runat="server" id="hideConsultationFeeTopup" visible="false">
                            <div class="col-sm-3" runat="server">
                                <div class="form-group">
                                    <label>Consultation Billing Type</label>
                                    <asp:DropDownList ID="ddlConsulationTypeTopup" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlVisitationReasonTopup_SelectedIndexChanged" class="form-control"></asp:DropDownList>

                                </div>
                            </div>
                            <div class="col-sm-3">
                                <div class="form-group">
                                    <label>Consultation Type  </label>
                                    <asp:DropDownList ID="ddlConsultationVisitTypetopup" runat="server" class="form-control">
                                        <asp:ListItem>Select Consultation Type</asp:ListItem>
                                        <asp:ListItem Value="DAY 1">DAY 1</asp:ListItem>
                                        <asp:ListItem Value="REVIEW">REVIEW</asp:ListItem>
                                        <asp:ListItem Value="SUBSEQUENT REVIEWS">SUBSEQUENT REVIEWS</asp:ListItem>
                                    </asp:DropDownList>

                                </div>
                            </div>
                            <div class="col-sm-3">
                                <div class="form-group">
                                    <label runat="server" id="lblBillingTopup">Topup Amount </label>
                                    <asp:TextBox ID="txtTopuBillingAmount" runat="server" Enabled="false" class="form-control"></asp:TextBox>
                                    <asp:HiddenField ID="hfTopupId" runat="server" />
                                </div>
                            </div>

                            <div class="col-sm-3">
                                <div class="form-group">
                                    <label style="color: red; font-weight: bold;" runat="server" id="Label3">Topup Fee Status </label>
                                    <asp:DropDownList ID="ddlTopuPaymentStatus" runat="server" class="form-control">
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
                                    OnClientClick="return confirm('Are you sure you want to cancel this record?');" Class="btn btn-dark" Text="Cancel" OnClick="CancelButton_Click" />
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
