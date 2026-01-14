<%@ Control Language="C#" AutoEventWireup="true" CodeFile="paymentadd.ascx.cs" Inherits="paymentadd" %>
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

    .myHighlightClass {
        background-color: #1686db;
    }
</style>

<script src="/js/jquery-1.10.0.min.js" type="text/javascript"></script>
<script src="/js/jquery-ui.min.js" type="text/javascript"></script>
<link href="/css/jqueryui.css" rel="Stylesheet" type="text/css" />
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
                <h4 class="page-title text-truncate text-dark font-weight-medium mb-1">Payment & Receipts</h4>
                <div class="d-flex align-items-center">
                    <nav aria-label="breadcrumb">
                        <ol class="breadcrumb m-0 p-0">
                            <li class="breadcrumb-item"><a href="index.html" class="text-muted">Home</a></li>
                            <li class="breadcrumb-item text-muted active" aria-current="page">Payment & Receipts</li>
                        </ol>
                    </nav>
                </div>
            </div>
        </div>
    </div>


    <%--<div style="width: 45%; margin: auto; text-align: center">
                Search by Patient's Number or Name
    <asp:TextBox ID="txtSearch" class="form-control" runat="server" Width="100%"></asp:TextBox>
                <asp:HiddenField ID="hfSearchId" runat="server" />
                <asp:Button ID="Button1" runat="server" CausesValidation="true" OnClick="Submit" class="btn btn-success" Text="Search" />
            </div>--%>
    <div class="container-fluid" runat="server" id="HidePanel" visible="true">
        <div class="panel-body" runat="server" id="patientBillDiv" visible="false">
            <div class="row">
                <div class="col-sm-12" id="Panel1" runat="server">
                    <div class="row">
                        <div class="col-12">
                            <div class="card">
                                <div class="card-body">
                                    <div class="panel-heading">
                                        <h4 class="panel-title">RECORD PATIENT&#39;S PAYMENT</h4>
                                    </div>
                                    <p style="color: #FF0000; text-align: center">
                                        <asp:Label ID="MessageLabel" runat="server" Style="color: #FF0000"></asp:Label>
                                    </p>
                                    <asp:HiddenField ID="hfUniqueIdentifier" runat="server" />

                                    <div class="col-sm-12">
                                        <div class="panel-body">
                                            <div class="row">
                                                <div class="col-sm-10">
                                                    <div class="form-body">
                                                        <label>Patient Name</label>
                                                        <asp:TextBox ID="txtSearch" class="form-control" runat="server" Width="100%"></asp:TextBox>
                                                        <asp:HiddenField ID="hfSearchId" runat="server" />
                                                    </div>
                                                </div>

                                                <div class="col-sm-2">
                                                    <div class="form-body">
                                                        <label>&nbsp; </label>
                                                        <br />
                                                        <asp:Button ID="Button1" runat="server" CausesValidation="true" OnClick="Submit" class="btn btn-primary" Text="Search" />
                                                    </div>
                                                </div>
                                                <div class="col-sm-12 form-group" style="width: 33%">
                                                    <label>Filter by Date</label>
                                                    <asp:TextBox runat="server" ID="txtFilterbyDate" TextMode="Date" class="form-control" AutoPostBack="true" OnTextChanged="txtFilterbyDate_TextChanged"></asp:TextBox>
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
            <div class="row">
                <div class="col-12">
                    <div class="card">
                        <div class="card-body">
                            <label>List of Pending Payments</label>
                            <table id="tblEmpDetailsx" class="table table-bordered" style="width: 100%;">
                                <tr class="altRow bg-dark text-white">
                                    <td><b>No</b></td>
                                    <td><b>Patient Name</b></td>
                                    <td><b>Action</b></td>
                                </tr>
                                <asp:ListView ID="gvPendingPayments" runat="server" OnItemCommand="gvPendingPayments_ItemCommand" OnItemDataBound="gvPendingPayments_ItemDataBound">
                                    <ItemTemplate>
                                        <tr class='<%#Convert.ToBoolean(Container.DataItemIndex % 2) ? "altRow" : "normalRow" %>'>
                                            <td><%#Container.DataItemIndex+1 %></td>
                                            <td>
                                                <asp:Label ID="lblName" runat="server" Text='<%#Eval("Name") %>'></asp:Label>
                                                <asp:HiddenField ID="PatientId" Value='<%#Eval("PatientId") %>' runat="server" />
                                                <asp:HiddenField ID="BillDate" Value='<%#Eval("BillDate") %>' runat="server" />
                                            </td>
                                            <td>
                                                <asp:LinkButton ID="lnkView" runat="server" CausesValidation="false" CommandArgument='<%#Bind("PatientId") %>' CommandName="View" ToolTip="Click to view patient's bill"><i style="color:orangered;" class="fa fa-eye"></i>&nbsp;View</asp:LinkButton>
                                            </td>
                                    </ItemTemplate>
                                </asp:ListView>
                            </table>
                            <asp:HiddenField ID="hfPatientId" runat="server" />
                            <asp:HiddenField ID="hfPatientName" runat="server" />
                        </div>
                    </div>
                    <div class="row" runat="server" id="hidePatientDetails" visible="false">
                        <div class="col-md-4" runat="server" visible="false" id="hideScheme">
                            <div class="form-group">
                                <label>Scheme/HMO Name </label>
                                &nbsp;
                                    <asp:DropDownList ID="ddlSchemeName" runat="server" class="form-control"></asp:DropDownList>

                            </div>
                        </div>

                        <div class="col-sm-2">
                            <div class="form-group">
                                <label>Patient ID</label>
                                <asp:TextBox ID="txtPatientID" class="form-control" runat="server" ReadOnly="true"></asp:TextBox>
                            </div>
                        </div>

                        <div class="col-sm-2">
                            <div class="form-group">
                                <label>Date of Birth</label>
                                <asp:TextBox ID="txtDOB" class="form-control" runat="server" AutoComplete="off" ReadOnly="true"></asp:TextBox>
                            </div>
                        </div>
                        <div class="col-sm-2">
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
                    </div>
                </div>
            </div>

            <div class="row">
                <div class="col-12">
                    <div class="card">
                        <div class="card-body">
                            <div runat="server" id="grid1" visible="false">
                                <div class="row">
                                    <div class="col-sm-12">
                                        <table id="tblEmpDetails" class="table table-striped table-bordered" style="width: 100%;">
                                            <tr class="altRow bg-dark text-white">
                                                <td>
                                                    <asp:CheckBox runat="server" ID="chkAll" AutoPostBack="true" OnCheckedChanged="chkAll_CheckedChanged" /></td>
                                                <td><b>No</b></td>
                                                <td><b>Patient Name</b></td>
                                                <td><b>Billing Type</b></td>
                                                <td><b>Description</b></td>
                                                <td style="text-align: right"><b>Amount</b></td>
                                                <td style="text-align: right"><b>Total</b></td>
                                                <td><b>Bill Date</b></td>
                                            </tr>
                                            <asp:ListView ID="ListViewData" runat="server">
                                                <ItemTemplate>
                                                    <tr class="<%#Convert.ToBoolean(Container.DataItemIndex % 2) ? "altRow" : "normalRow" %>">
                                                        <td>
                                                            <asp:CheckBox runat="server" ID="chkSingle" AutoPostBack="true" OnCheckedChanged="chkSingle_CheckedChanged" /></td>
                                                        <td><%#Container.DataItemIndex+1 %></td>
                                                        <td>
                                                            <asp:Label ID="lblName" runat="server" Text='<%#Eval("Name") %>'></asp:Label>
                                                        </td>
                                                        <td>
                                                            <asp:Label ID="lblBillingType" runat="server" Text='<%#Eval("BillingType") %>'></asp:Label>
                                                            <asp:HiddenField ID="BillingTypeId" Value='<%#Eval("BillingTypeId") %>' runat="server" />
                                                            <asp:HiddenField ID="BillStateDetailsId" Value='<%#Eval("PatientBillStateDetailsId") %>' runat="server" />
                                                            <asp:HiddenField ID="PatientVisitRecordId" Value='<%#Eval("PatientVisitRecordId") %>' runat="server" />
                                                        </td>
                                                        <td>
                                                            <asp:Label ID="lblDescription" runat="server" Text='<%#Eval("Description") %>'></asp:Label></td>
                                                        <td style="text-align: right">
                                                            <asp:Label ID="lblAmount" runat="server" Text='<%#Eval("Amount") %>'></asp:Label></td>
                                                        <td style="text-align: right">
                                                            <asp:Label ID="lblTotal" runat="server" Text='<%#Eval("Total") %>'></asp:Label></td>
                                                        <td>
                                                            <asp:Label ID="lblBillDate" runat="server" Text='<%#Eval("BillDate") %>'></asp:Label></td>

                                                </ItemTemplate>
                                            </asp:ListView>


                                        </table>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-md-6">
                                        <div class="form-group">
                                            <label>Total Amount</label>
                                            <asp:TextBox ID="TotalAmttxt" class="form-control" runat="server" AutoComplete="Off"></asp:TextBox>

                                        </div>
                                    </div>

                                    <div class="col-md-6">
                                        <div class="form-group">
                                            <label style="color: red">Mode of Payment</label>
                                            <asp:DropDownList ID="ddlpay" class="form-control" runat="server">
                                                <asp:ListItem>Select Mode of Payment</asp:ListItem>
                                                <asp:ListItem Value="Cash">Cash</asp:ListItem>
                                                <asp:ListItem Value="POS">POS</asp:ListItem>
                                                <asp:ListItem Value="Deposit">Deposit</asp:ListItem>
                                                <asp:ListItem Value="HMO">HMO</asp:ListItem>
                                                <asp:ListItem Value="Cheque">Cheque</asp:ListItem>
                                                <asp:ListItem Value="Internet/Mobile Transfer">Internet/Mobile Transfer</asp:ListItem>
                                                <asp:ListItem Value="Bank Teller">Bank Teller</asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-md-6">
                                        <div class="form-group">
                                            <label>Amount Paid</label>

                                            <asp:TextBox ID="txtamount" class="form-control" runat="server" AutoComplete="Off"></asp:TextBox>

                                        </div>
                                    </div>

                                    <div class="col-md-6">
                                        <div class="form-group">
                                            <label>Date Paid</label>
                                            <asp:TextBox ID="txtdate" runat="server" class="form-control" TextMode="Date" AutoComplete="Off"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ErrorMessage="Required" ControlToValidate="txtdate" SetFocusOnError="true" EnableClientScript="true" ForeColor="Red"></asp:RequiredFieldValidator>
                                        </div>
                                    </div>
                                </div>

                                <div class="clearfix"></div>
                                <asp:Button ID="SubmitButton" runat="server" CausesValidation="true" class="btn btn-info" Text="Submit" OnClick="SubmitButton_Click1" />
                                &nbsp;<asp:Button ID="CancelButton" runat="server"
                                    OnClientClick="return confirm('Are you sure you want to cancel this record?');" Class="btn btn-dark" Text="Cancel" OnClick="CancelButton_Click" />

                            </div>
                            <%-- ends of grid1 --%>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <div style="text-align: center; background-color: #FFF; font-size: 16px; padding: 10%; margin-left: 13px; margin-right: 13px" runat="server" id="hideNoRecord" visible="false">
            <p>No Payment Record Found!</p>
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
    document.getElementById("app7").classList.add("active");
    document.getElementById("app7").nextElementSibling.style.display = "block";
</script>
